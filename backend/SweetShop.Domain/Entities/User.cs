
using SweetShop.Domain.Entities;

namespace SweetShop.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public string? PasswordResetCodeHash { get; set; }
    public DateTime? PasswordResetExpiresAt { get; set; }
    public DateTime? PasswordResetRequestedAt { get; set; }
    public int PasswordResetAttempts { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; }
}
