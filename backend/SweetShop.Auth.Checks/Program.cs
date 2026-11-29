using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SweetShop.API.Controllers;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Application.Services;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;
using SweetShop.Infrastructure.Repositories;
using SweetShop.Infrastructure.Services;

// Relational integration checks. No SMS provider or running SQL Server is required.
using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
await using var db = new SweetShopDbContext(new DbContextOptionsBuilder<SweetShopDbContext>()
    .UseSqlite(connection).Options);
await db.Database.EnsureCreatedAsync();
var hasher = new BCryptPasswordHasher();
var role = new Role { Name = "Customer" };
var user = new User
{
    FirstName = "Test", LastName = "Customer", PhoneNumber = "09123456789",
    PasswordHash = hasher.HashPassword("old-password"), IsActive = true, Role = role
};
db.Users.Add(user);
await db.SaveChangesAsync();
db.RefreshTokens.Add(new RefreshToken
{
    UserId = user.Id, TokenHash = "old-refresh-token", ExpiresAt = DateTime.UtcNow.AddDays(1)
});
await db.SaveChangesAsync();
db.ChangeTracker.Clear();
var repository = new PasswordResetRepository(db);
var sender = new TestSender();
var service = new PasswordResetService(repository, sender, hasher);
var phone = user.PhoneNumber;
var forgot = new ForgotPasswordRequestDto { PhoneNumber = phone };
var count = 0;

void Check(bool condition, string name)
{
    if (!condition) throw new Exception($"FAIL: {name}");
    Console.WriteLine($"PASS: {name}");
    count++;
}

ResetPasswordRequestDto Reset(string? code = null, string? number = null) => new()
{
    PhoneNumber = number ?? phone, Code = code ?? sender.Code!,
    NewPassword = "new-password", ConfirmPassword = "new-password"
};

async Task AllowResend() => await db.Users.ExecuteUpdateAsync(s =>
    s.SetProperty(u => u.PasswordResetRequestedAt, DateTime.UtcNow.AddMinutes(-2)));

await service.ForgotPasswordAsync(new() { PhoneNumber = "09999999999" });
Check(sender.Sent == 0, "Unknown account gets no code");
await service.ForgotPasswordAsync(forgot);
var stored = await db.Users.AsNoTracking().SingleAsync();
Check(sender.Sent == 1 && sender.Code?.Length == 6 && sender.Code.All(char.IsAsciiDigit), "Six digit OTP delivered");
Check(stored.PasswordResetCodeHash != sender.Code && hasher.VerifyPassword(sender.Code!, stored.PasswordResetCodeHash!),
    "Only a BCrypt hash is stored");
Check(stored.PasswordResetExpiresAt > DateTime.UtcNow.AddMinutes(4) &&
    stored.PasswordResetExpiresAt <= DateTime.UtcNow.AddMinutes(5), "OTP expires in five minutes");
await service.ForgotPasswordAsync(forgot);
Check(sender.Sent == 1, "Resend cooldown enforced");
Check(!await service.ResetPasswordAsync(Reset(number: "09999999999")), "Code cannot reset another account");
var wrongCode = sender.Code == "000000" ? "111111" : "000000";
Check(!await service.ResetPasswordAsync(Reset(wrongCode)), "Wrong code rejected");
Check(await service.ResetPasswordAsync(Reset()), "Correct code resets password");
stored = await db.Users.AsNoTracking().SingleAsync();
Check(hasher.VerifyPassword("new-password", stored.PasswordHash) &&
    !hasher.VerifyPassword("old-password", stored.PasswordHash), "New password replaces old password");
Check(stored.PasswordResetCodeHash == null && stored.PasswordResetExpiresAt == null, "Code consumed");
Check((await db.RefreshTokens.AsNoTracking().SingleAsync()).RevokedAt != null, "Existing refresh token revoked");
Check(!await service.ResetPasswordAsync(Reset()), "OTP replay rejected");

await AllowResend();
await service.ForgotPasswordAsync(forgot);
await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.PasswordResetExpiresAt, DateTime.UtcNow.AddSeconds(-1)));
Check(!await service.ResetPasswordAsync(Reset()), "Expired code rejected");

await AllowResend();
await service.ForgotPasswordAsync(forgot);
wrongCode = sender.Code == "000000" ? "111111" : "000000";
for (var i = 0; i < 5; i++)
    Check(!await service.ResetPasswordAsync(Reset(wrongCode)), $"Wrong attempt {i + 1} rejected");
Check(!await service.ResetPasswordAsync(Reset()), "Correct code rejected after five wrong attempts");

await AllowResend();
var oldHash = (await db.Users.AsNoTracking().SingleAsync()).PasswordResetCodeHash!;
await service.ForgotPasswordAsync(forgot);
// Compare hashes instead of random code values: random OTP values can legitimately repeat.
Check(!await repository.TryResetAsync(phone, oldHash, "unused",
    DateTime.UtcNow, default), "Replaced challenge cannot be consumed");
Check(await service.ResetPasswordAsync(Reset()), "New challenge works after attempt exhaustion");

await AllowResend();
await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false));
var sentBefore = sender.Sent;
await service.ForgotPasswordAsync(forgot);
Check(sender.Sent == sentBefore, "Inactive account receives no code");
await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, true));
await service.ForgotPasswordAsync(forgot);
await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.IsDeleted, true));
Check(!await service.ResetPasswordAsync(Reset()), "Deleted account cannot reset password");
await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.IsDeleted, false));

await AllowResend();
sender.Fail = true;
await service.ForgotPasswordAsync(forgot);
Check((await db.Users.AsNoTracking().SingleAsync()).PasswordResetCodeHash == null,
    "Failed delivery revokes the challenge without leaking account existence");
sender.Fail = false;

await AllowResend();
await service.ForgotPasswordAsync(forgot);
var beforeRollback = await db.Users.AsNoTracking().SingleAsync();
db.RefreshTokens.Add(new RefreshToken
{
    UserId = user.Id, TokenHash = "refresh-for-rollback", ExpiresAt = DateTime.UtcNow.AddDays(1)
});
await db.SaveChangesAsync();
db.ChangeTracker.Clear();
await db.Database.ExecuteSqlRawAsync("""
    CREATE TRIGGER reject_refresh_revocation BEFORE UPDATE ON RefreshTokens
    BEGIN SELECT RAISE(ABORT, 'Simulated revocation failure'); END;
    """);
try
{
    await service.ResetPasswordAsync(Reset());
    throw new Exception("Expected refresh revocation failure.");
}
catch (SqliteException)
{
    var afterRollback = await db.Users.AsNoTracking().SingleAsync();
    Check(afterRollback.PasswordHash == beforeRollback.PasswordHash &&
        afterRollback.PasswordResetCodeHash == beforeRollback.PasswordResetCodeHash,
        "Password change and code consumption roll back if refresh revocation fails");
}
await db.Database.ExecuteSqlRawAsync("DROP TRIGGER reject_refresh_revocation;");
Check(await service.ResetPasswordAsync(Reset()), "Code remains usable after transaction rollback");

var unavailable = new PasswordResetService(repository, new UnavailablePasswordResetSender(), hasher);
var controller = new AuthController(null!, unavailable);
var unavailableResult = await controller.ForgotPassword(forgot, default) as ObjectResult;
Check(unavailableResult?.StatusCode == 503, "Missing SMS provider returns 503");
controller = new AuthController(null!, service);
Check(await controller.ForgotPassword(new() { PhoneNumber = "09999999999" }, default) is OkObjectResult,
    "Unknown account receives generic HTTP 200");
Check(await controller.ResetPassword(Reset("123456"), default) is BadRequestObjectResult,
    "Invalid challenge returns HTTP 400");

bool Valid(object dto) => Validator.TryValidateObject(dto, new ValidationContext(dto), [], true);
Check(!Valid(new ForgotPasswordRequestDto { PhoneNumber = "bad" }), "Invalid phone rejected");
var request = Reset("123456"); request.ConfirmPassword = "different";
Check(!Valid(request), "Password confirmation required");
request = Reset("123456"); request.NewPassword = request.ConfirmPassword = "short";
Check(!Valid(request), "Short password rejected");
request.NewPassword = request.ConfirmPassword = new string('ژ', 40);
Check(!Valid(request), "BCrypt byte limit enforced for Unicode passwords");
Console.WriteLine($"All {count} checks passed.");

sealed class TestSender : IPasswordResetSender
{
    public bool IsConfigured => true;
    public int Sent { get; private set; }
    public string? Code { get; private set; }
    public bool Fail { get; set; }
    public Task SendAsync(string phoneNumber, string code, DateTime expiresAt, CancellationToken cancellationToken)
    {
        if (Fail) throw new HttpRequestException("Simulated delivery failure", null, HttpStatusCode.BadGateway);
        Sent++; Code = code;
        return Task.CompletedTask;
    }
}
