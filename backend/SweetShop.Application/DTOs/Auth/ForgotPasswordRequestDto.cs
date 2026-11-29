using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Auth;

public class ForgotPasswordRequestDto
{
    [Required, RegularExpression(@"\+?[0-9]{10,15}")]
    public string PhoneNumber { get; set; } = string.Empty;
}
