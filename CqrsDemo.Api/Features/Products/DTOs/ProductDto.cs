namespace CqrsDemo.Api.Features.Products.DTOs;

/// <summary>
/// Data Transfer Object returned to API consumers.
/// The DTO controls exactly what data leaves the API — the domain entity
/// never travels across the wire, which keeps internal details private.
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
