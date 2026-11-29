using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Infrastructure.Services;

public class UnavailablePasswordResetSender : IPasswordResetSender
{
    public bool IsConfigured => false;

    #region [ SendAsync ]
    public Task SendAsync(string phoneNumber, string code, DateTime expiresAt, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Password reset delivery is not configured.");
    #endregion
}
