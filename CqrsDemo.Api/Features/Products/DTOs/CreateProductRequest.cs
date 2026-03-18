namespace CqrsDemo.Api.Features.Products.DTOs;

/// <summary>
/// Request body payload for POST /api/products.
/// Using a dedicated request DTO means the controller does not expose the
/// domain entity directly and allows independent validation rules.
/// </summary>
public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;
}
