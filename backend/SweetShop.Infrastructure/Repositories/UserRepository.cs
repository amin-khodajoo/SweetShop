using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly SweetShopDbContext _context;

    #region [ Ctor ]
    public UserRepository(SweetShopDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetByPhoneNumber ]
    public Task<User?> GetByPhoneNumberAsync(string phoneNumber)
    {
        return _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber && !u.IsDeleted);
    }
    #endregion

    #region [ GetById ]
    public Task<User?> GetByIdAsync(int userId)
    {
        return _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
    }
    #endregion

    #region [ GetAll ]
    public Task<List<User>> GetAllAsync()
    {
        return _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => !u.IsDeleted)
            .ToListAsync();
    }
    #endregion

    #region [ Add ]
    public void Add(User user)
    {
        _context.Users.Add(user);
    }
    #endregion
}
