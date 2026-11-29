using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly SweetShopDbContext _context;

    #region [ Ctor ]
    public RoleRepository(SweetShopDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetByName ]
    public Task<Role?> GetByNameAsync(string name)
    {
        return _context.Roles.FirstOrDefaultAsync(r => r.Name == name);
    }
    #endregion
}
