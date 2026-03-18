namespace CqrsDemo.BlazorApp.Models;

/// <summary>
/// Mirror of the API's ProductDto. Kept in the Blazor project so it can be
/// deserialized from JSON responses without a shared class library dependency.
/// In a larger solution you would extract shared DTOs to a separate project.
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
