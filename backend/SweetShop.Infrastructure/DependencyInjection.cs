using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SweetShop.Application.Interfaces;
using SweetShop.Infrastructure.Data;
using SweetShop.Infrastructure.Repositories;

namespace SweetShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Server=localhost,1433;Database=SweetShopDb;User Id=sa;Password=Your_Strong_Password123!;TrustServerCertificate=True;";

        services.AddDbContext<SweetShopDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPersonRepository, PersonRepository>();

        return services;
    }
}
