using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;

namespace CqrsDemo.Api.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Command to update an existing product.
/// The Id routes the command to the correct record; the remaining
/// parameters carry the new values.
/// Returns null when no product with that Id exists (controller returns 404).
/// </summary>
public record UpdateProductCommand(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category) : IRequest<ProductDto?>;
