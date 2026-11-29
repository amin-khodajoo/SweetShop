using Microsoft.Extensions.Options;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Application.Options;
using SweetShop.Domain.Entities;

namespace SweetShop.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly AuthTokenOptions _tokenOptions;

    #region [ Ctor ]
    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IOptions<AuthTokenOptions> tokenOptions)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _tokenOptions = tokenOptions.Value;
    }
    #endregion

    #region [ Register ]
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _userRepository.GetByPhoneNumberAsync(request.PhoneNumber);

        if (existingUser != null)
            throw new InvalidOperationException("کاربری با این شماره موبایل قبلاً ثبت‌نام کرده است.");

        var customerRole = await _roleRepository.GetByNameAsync("Customer");

        if (customerRole == null)
            throw new InvalidOperationException("نقش پیش‌فرض یافت نشد.");

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsActive = true,
            RoleId = customerRole.Id,
            Role = customerRole,
            CreatedAt = DateTime.UtcNow
        };

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync();

        return await GenerateAuthResponseAsync(user);
    }
    #endregion

    #region [ Login ]
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByPhoneNumberAsync(request.PhoneNumber);

        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("شماره موبایل یا رمز عبور اشتباه است.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("حساب کاربری غیرفعال است.");

        return await GenerateAuthResponseAsync(user);
    }
    #endregion

    #region [ RefreshToken ]
    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var storedToken = await _refreshTokenRepository.GetValidAsync(
            request.RefreshToken, DateTime.UtcNow);

        if (storedToken == null)
            throw new UnauthorizedAccessException("توکن معتبر نیست یا منقضی شده است.");

        if (!storedToken.User.IsActive)
            throw new UnauthorizedAccessException("حساب کاربری غیرفعال است.");

        // ابطال توکن قدیمی
        storedToken.RevokedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return await GenerateAuthResponseAsync(storedToken.User);
    }
    #endregion

    #region [ Logout ]
    public async Task LogoutAsync(string refreshToken)
    {
        var storedToken = await _refreshTokenRepository.GetActiveAsync(refreshToken);

        if (storedToken != null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
        }
    }
    #endregion

    #region [ GetCurrentUser ]
    public async Task<UserInfoDto> GetCurrentUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new KeyNotFoundException("کاربر یافت نشد.");

        return new UserInfoDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role?.Name ?? string.Empty
        };
    }
    #endregion

    // ─── private helpers ────────────────────────────────────────────────────────
    #region [ GenerateAuthResponse ] 
    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var rawRefreshToken = _jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = rawRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(_tokenOptions.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        };

        _refreshTokenRepository.Add(refreshToken);
        await _unitOfWork.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_tokenOptions.AccessTokenExpirationMinutes)
        };
    }
    #endregion
}
