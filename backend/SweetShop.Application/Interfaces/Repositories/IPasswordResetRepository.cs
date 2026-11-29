namespace SweetShop.Application.Interfaces.Repositories;

public interface IPasswordResetRepository
{
    Task<bool> TryIssueAsync(string phoneNumber, string codeHash, DateTime now, DateTime expiresAt,
        CancellationToken cancellationToken);
    Task<string?> RecordAttemptAsync(string phoneNumber, DateTime now, CancellationToken cancellationToken);
    Task<bool> TryResetAsync(string phoneNumber, string codeHash, string passwordHash, DateTime now,
        CancellationToken cancellationToken);
    Task RevokeAsync(string phoneNumber, string codeHash, CancellationToken cancellationToken);
}
