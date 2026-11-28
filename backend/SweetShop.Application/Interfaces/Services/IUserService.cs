using SweetShop.Application.DTOs.Auth;

namespace SweetShop.Application.Interfaces.Services;

public interface IUserService
{
    Task<List<UserInfoDto>> GetAllUsersAsync();
}
