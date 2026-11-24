using Microsoft.EntityFrameworkCore;
using SweetShop.Domain.Entities;

namespace SweetShop.Infrastructure.Data;

public class SweetShopDbContext : DbContext
{
    public SweetShopDbContext(DbContextOptions<SweetShopDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SweetShopDbContext).Assembly
        );
    }
}
