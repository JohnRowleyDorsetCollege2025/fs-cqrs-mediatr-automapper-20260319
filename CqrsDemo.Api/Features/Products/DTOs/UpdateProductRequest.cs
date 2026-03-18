namespace CqrsDemo.Api.Features.Products.DTOs;

/// <summary>
/// Request body payload for PUT /api/products/{id}.
/// Intentionally mirrors CreateProductRequest — but in a real system these
/// might diverge (e.g. some fields become non-updatable after creation).
/// </summary>
public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;
}
