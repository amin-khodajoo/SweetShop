namespace SweetShop.Application.Interfaces.Services;

public interface IPasswordResetSender
{
    bool IsConfigured { get; }
    Task SendAsync(string phoneNumber, string code, DateTime expiresAt, CancellationToken cancellationToken);
}
