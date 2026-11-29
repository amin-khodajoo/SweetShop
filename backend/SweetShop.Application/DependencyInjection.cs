using Microsoft.Extensions.DependencyInjection;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Application.Services;

namespace SweetShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
