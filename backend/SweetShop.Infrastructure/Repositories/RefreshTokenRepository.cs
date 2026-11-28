using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly SweetShopDbContext _context;

    public RefreshTokenRepository(SweetShopDbContext context)
    {
        _context = context;
    }

    public Task<RefreshToken?> GetValidAsync(string token, DateTime utcNow)
    {
        return _context.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == token &&
                rt.RevokedAt == null &&
                rt.ExpiresAt > utcNow &&
                !rt.IsDeleted);
    }

    public Task<RefreshToken?> GetActiveAsync(string token)
    {
        return _context.RefreshTokens.FirstOrDefaultAsync(rt =>
            rt.TokenHash == token &&
            rt.RevokedAt == null &&
            !rt.IsDeleted);
    }

    public void Add(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
    }
}
