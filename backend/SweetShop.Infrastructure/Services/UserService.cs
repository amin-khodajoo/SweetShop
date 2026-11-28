using Microsoft.EntityFrameworkCore;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly SweetShopDbContext _context;

    public UserService(SweetShopDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserInfoDto>> GetAllUsersAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => !u.IsDeleted)
            .Select(u => new UserInfoDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role != null ? u.Role.Name : string.Empty
            })
            .ToListAsync();
    }
}
