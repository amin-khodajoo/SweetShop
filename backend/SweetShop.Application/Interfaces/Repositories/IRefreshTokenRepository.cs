using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetValidAsync(string token, DateTime utcNow);
    Task<RefreshToken?> GetActiveAsync(string token);
    void Add(RefreshToken refreshToken);
}
