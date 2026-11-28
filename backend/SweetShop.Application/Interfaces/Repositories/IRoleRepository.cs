using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string name);
}
