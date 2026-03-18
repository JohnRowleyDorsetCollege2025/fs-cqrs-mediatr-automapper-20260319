namespace CqrsDemo.Api.Models;

/// <summary>
/// The domain entity stored in the database.
/// Keep domain models separate from DTOs — the entity belongs to the data layer,
/// DTOs belong to the presentation layer.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
