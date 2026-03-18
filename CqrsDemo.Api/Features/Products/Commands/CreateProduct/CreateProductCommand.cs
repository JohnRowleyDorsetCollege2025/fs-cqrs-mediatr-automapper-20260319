using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;

namespace CqrsDemo.Api.Features.Products.Commands.CreateProduct;

/// <summary>
/// CQRS Command — represents the intent to CREATE a product.
///
/// Key rules for commands:
///   • Implement IRequest&lt;TResponse&gt; (or IRequest for fire-and-forget).
///   • They mutate state and must NOT be cached.
///   • Should carry all the data needed to complete the operation.
///
/// Returning the created ProductDto lets the controller respond with
/// HTTP 201 Created and the new resource — a REST best practice.
/// </summary>
public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category) : IRequest<ProductDto>;
