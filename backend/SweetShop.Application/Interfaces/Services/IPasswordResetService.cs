using SweetShop.Application.DTOs.Auth;

namespace SweetShop.Application.Interfaces.Services;

public interface IPasswordResetService
{
    Task ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default);
}
