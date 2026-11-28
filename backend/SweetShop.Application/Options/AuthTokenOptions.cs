namespace SweetShop.Application.Options;

public class AuthTokenOptions
{
    public int AccessTokenExpirationMinutes { get; set; } = 60;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
