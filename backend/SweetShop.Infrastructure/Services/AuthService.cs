using Microsoft.EntityFrameworkCore;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;

namespace SweetShop.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly SweetShopDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthService(
        SweetShopDbContext context,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        // بررسی تکراری نبودن شماره موبایل
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber && !u.IsDeleted);

        if (existingUser != null)
            throw new InvalidOperationException("کاربری با این شماره موبایل قبلاً ثبت‌نام کرده است.");

        // دریافت نقش پیش‌فرض (Customer)
        var customerRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Customer");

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
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // بارگذاری Role برای تولید توکن
        await _context.Entry(user).Reference(u => u.Role).LoadAsync();

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber && !u.IsDeleted);

        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("شماره موبایل یا رمز عبور اشتباه است.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("حساب کاربری غیرفعال است.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var storedToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == request.RefreshToken &&
                rt.RevokedAt == null &&
                rt.ExpiresAt > DateTime.UtcNow &&
                !rt.IsDeleted);

        if (storedToken == null)
            throw new UnauthorizedAccessException("توکن معتبر نیست یا منقضی شده است.");

        if (!storedToken.User.IsActive)
            throw new UnauthorizedAccessException("حساب کاربری غیرفعال است.");

        // ابطال توکن قدیمی
        storedToken.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GenerateAuthResponseAsync(storedToken.User);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == refreshToken &&
                rt.RevokedAt == null &&
                !rt.IsDeleted);

        if (storedToken != null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<UserInfoDto> GetCurrentUserAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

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

    // ─── private helpers ────────────────────────────────────────────────────────

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var rawRefreshToken = _jwtService.GenerateRefreshToken();

        var refreshExpirationDays = int.Parse(
            _configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = rawRefreshToken,   // plain token به عنوان کلید جستجو
            ExpiresAt = DateTime.UtcNow.AddDays(refreshExpirationDays),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var expirationMinutes = int.Parse(jwtSettings["AccessTokenExpirationMinutes"] ?? "60");

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };
    }
}
