using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces;

public interface IPersonRepository
{
    Task<IEnumerable<Person>> GetAllAsync();
    Task<Person?> GetByIdAsync(int id);
}
