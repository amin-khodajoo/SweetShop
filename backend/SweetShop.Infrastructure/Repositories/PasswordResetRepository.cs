using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class PasswordResetRepository(SweetShopDbContext context) : IPasswordResetRepository
{
    #region [ TryIssue ]
    public async Task<bool> TryIssueAsync(string phoneNumber, string codeHash, DateTime now, DateTime expiresAt,
        CancellationToken cancellationToken)
    {
        var cooldown = now.AddMinutes(-1);
        var affected = await context.Users
            .Where(u => u.PhoneNumber == phoneNumber && u.IsActive && !u.IsDeleted &&
                (u.PasswordResetRequestedAt == null || u.PasswordResetRequestedAt <= cooldown))
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.PasswordResetCodeHash, codeHash)
                .SetProperty(u => u.PasswordResetExpiresAt, expiresAt)
                .SetProperty(u => u.PasswordResetRequestedAt, now)
                .SetProperty(u => u.PasswordResetAttempts, 0), cancellationToken);
        return affected == 1;
    }
    #endregion

    #region [ RecordAttempt ]
    public async Task<string?> RecordAttemptAsync(string phoneNumber, DateTime now, CancellationToken cancellationToken)
    {
        var hash = await context.Users.AsNoTracking()
            .Where(u => u.PhoneNumber == phoneNumber && u.IsActive && !u.IsDeleted &&
                u.PasswordResetExpiresAt > now && u.PasswordResetAttempts < 5)
            .Select(u => u.PasswordResetCodeHash).FirstOrDefaultAsync(cancellationToken);
        if (hash == null)
            return null;

        // Conditional increment enforces five attempts even across concurrent requests.
        var affected = await context.Users
            .Where(u => u.PhoneNumber == phoneNumber && u.IsActive && !u.IsDeleted &&
                u.PasswordResetCodeHash == hash && u.PasswordResetExpiresAt > now && u.PasswordResetAttempts < 5)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.PasswordResetAttempts,
                u => u.PasswordResetAttempts + 1), cancellationToken);
        return affected == 1 ? hash : null;
    }
    #endregion

    #region [ TryReset ]
    public async Task<bool> TryResetAsync(string phoneNumber, string codeHash, string passwordHash, DateTime now,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        // The password change consumes the code atomically; only one request can succeed.
        var affected = await context.Users
            .Where(u => u.PhoneNumber == phoneNumber && u.IsActive && !u.IsDeleted &&
                u.PasswordResetCodeHash == codeHash && u.PasswordResetExpiresAt > now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.PasswordHash, passwordHash)
                .SetProperty(u => u.PasswordResetCodeHash, (string?)null)
                .SetProperty(u => u.PasswordResetExpiresAt, (DateTime?)null), cancellationToken);
        if (affected != 1)
            return false;

        await context.RefreshTokens
            .Where(t => t.User.PhoneNumber == phoneNumber && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
    #endregion

    #region [ Revoke ]
    public async Task RevokeAsync(string phoneNumber, string codeHash, CancellationToken cancellationToken)
    {
        await context.Users.Where(u => u.PhoneNumber == phoneNumber && u.PasswordResetCodeHash == codeHash)
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.PasswordResetCodeHash, (string?)null)
                .SetProperty(u => u.PasswordResetExpiresAt, (DateTime?)null), cancellationToken);
    }
    #endregion
}
