using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int? GetUserIdFromToken(string accessToken);
}
