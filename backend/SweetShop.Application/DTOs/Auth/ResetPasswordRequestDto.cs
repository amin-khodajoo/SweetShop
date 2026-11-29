using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SweetShop.Application.DTOs.Auth;

public class ResetPasswordRequestDto : IValidatableObject
{
    [Required, RegularExpression(@"\+?[0-9]{10,15}")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, RegularExpression("^[0-9]{6}$")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(72, MinimumLength = 8)]
    public string NewPassword { get; set; } = string.Empty;

    [Required, Compare(nameof(NewPassword))]
    public string ConfirmPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // BCrypt limits passwords by UTF-8 bytes, not characters.
        if (Encoding.UTF8.GetByteCount(NewPassword ?? string.Empty) > 72)
            yield return new ValidationResult("Password must not exceed 72 UTF-8 bytes.", [nameof(NewPassword)]);
    }
}
