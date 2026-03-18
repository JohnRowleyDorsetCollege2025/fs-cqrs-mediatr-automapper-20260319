using CqrsDemo.Api.Models;

namespace CqrsDemo.Api.Data;

/// <summary>
/// Seeds the in-memory database with sample data on startup.
/// Because the in-memory database is recreated each run, seeding here
/// is safe and avoids duplicate-key errors.
/// </summary>
public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Products.Any()) return;

        var products = new List<Product>
        {
            new() { Name = "Laptop Pro 15",       Description = "High-performance laptop with 32GB RAM",      Price = 1299.99m, StockQuantity = 15, Category = "Electronics", CreatedAt = DateTime.UtcNow.AddDays(-30) },
            new() { Name = "Wireless Headphones", Description = "Noise-cancelling Bluetooth headphones",      Price = 249.99m,  StockQuantity = 42, Category = "Electronics", CreatedAt = DateTime.UtcNow.AddDays(-25) },
            new() { Name = "Standing Desk",        Description = "Adjustable height sit-stand desk",          Price = 599.00m,  StockQuantity = 8,  Category = "Furniture",   CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new() { Name = "Mechanical Keyboard",  Description = "Tactile switches, RGB backlit",             Price = 129.99m,  StockQuantity = 30, Category = "Electronics", CreatedAt = DateTime.UtcNow.AddDays(-15) },
            new() { Name = "Ergonomic Chair",      Description = "Lumbar support, fully adjustable",          Price = 449.00m,  StockQuantity = 12, Category = "Furniture",   CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new() { Name = "USB-C Hub",            Description = "7-in-1 hub with HDMI, USB 3.0 and SD card", Price = 49.99m,   StockQuantity = 60, Category = "Electronics", CreatedAt = DateTime.UtcNow.AddDays(-5)  },
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
