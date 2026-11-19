using SweetShop.Application.Interfaces;
using SweetShop.Domain.Entities;

namespace SweetShop.Application.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _personRepository;

    public PersonService(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        return await _personRepository.GetAllAsync();
    }

    public async Task<Person?> GetByIdAsync(int id)
    {
        return await _personRepository.GetByIdAsync(id);
    }
}
