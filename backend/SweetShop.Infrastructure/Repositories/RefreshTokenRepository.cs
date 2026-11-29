using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly SweetShopDbContext _context;

    #region [ Ctor ]
    public RefreshTokenRepository(SweetShopDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetValid ]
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
    #endregion

    #region [ GetActive ]
    public Task<RefreshToken?> GetActiveAsync(string token)
    {
        return _context.RefreshTokens.FirstOrDefaultAsync(rt =>
            rt.TokenHash == token &&
            rt.RevokedAt == null &&
            !rt.IsDeleted);
    }
    #endregion

    #region [ Add ]
    public void Add(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
    }
    #endregion
}
