using CqrsDemo.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CqrsDemo.Api.Data;

/// <summary>
/// EF Core DbContext. Configured with an in-memory database so no SQL Server
/// or connection string is needed — great for demos and unit tests.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure the decimal precision so EF doesn't warn about implicit precision.
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
    }
}
