using Microsoft.EntityFrameworkCore;
using SweetShop.Application.Interfaces;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Data;

namespace SweetShop.Infrastructure.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly SweetShopDbContext _context;

    public PersonRepository(SweetShopDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        return await _context.Persons.AsNoTracking().ToListAsync();
    }

    public async Task<Person?> GetByIdAsync(int id)
    {
        return await _context.Persons.FindAsync(id);
    }
}
