using System.Security.Cryptography;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Application.Services;

public class PasswordResetService : IPasswordResetService
{
    private readonly IPasswordResetRepository _repository;
    private readonly IPasswordResetSender _sender;
    private readonly IPasswordHasher _passwordHasher;

    #region [ Ctor ] 
    public PasswordResetService(
        IPasswordResetRepository repository,
        IPasswordResetSender sender,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _sender = sender;
        _passwordHasher = passwordHasher;
    }
#endregion

    #region [ ForgotPassword ]
    public async Task ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken = default)
    {
        // Check before looking up a user so configuration failures cannot reveal accounts.
        if (!_sender.IsConfigured)
            throw new InvalidOperationException("Password reset delivery is not configured.");

        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");
        var codeHash = _passwordHasher.HashPassword(code);
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(5);
        if (!await _repository.TryIssueAsync(request.PhoneNumber, codeHash, now, expiresAt, cancellationToken))
            return;

        try
        {
            await _sender.SendAsync(request.PhoneNumber, code, expiresAt, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            // Delivery failures use the same public response; never leave an undelivered code usable.
            // Only revoke this request, preserving any newer challenge.
            await _repository.RevokeAsync(request.PhoneNumber, codeHash, CancellationToken.None);
        }
    }
    #endregion

    #region [ ResetPassword ]
    public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default)
    {
        var codeHash = await _repository.RecordAttemptAsync(request.PhoneNumber, DateTime.UtcNow, cancellationToken);
        if (codeHash == null || !_passwordHasher.VerifyPassword(request.Code, codeHash))
            return false;

        var passwordHash = _passwordHasher.HashPassword(request.NewPassword);
        return await _repository.TryResetAsync(request.PhoneNumber, codeHash, passwordHash,
            DateTime.UtcNow, cancellationToken);
    }
    #endregion
}
