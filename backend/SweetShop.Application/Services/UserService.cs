using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    #region [ Ctor ]
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    #endregion

    #region [ GetAllUsers ]
    public async Task<List<UserInfoDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users
            .Select(u => new UserInfoDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role != null ? u.Role.Name : string.Empty
            })
            .ToList();
    }
    #endregion
}
