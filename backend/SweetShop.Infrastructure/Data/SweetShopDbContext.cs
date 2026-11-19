using Microsoft.EntityFrameworkCore;
using SweetShop.Domain.Entities;

namespace SweetShop.Infrastructure.Data;

public class SweetShopDbContext : DbContext
{
    public SweetShopDbContext(DbContextOptions<SweetShopDbContext> options) : base(options)
    {
    }

    public DbSet<Person> Persons => Set<Person>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        });
    }
}
