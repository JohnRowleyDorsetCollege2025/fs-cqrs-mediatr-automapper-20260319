using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;

namespace CqrsDemo.Api.Features.Products.Queries.GetAllProducts;

/// <summary>
/// CQRS Query — represents the intent to READ all products.
///
/// Key rules for queries:
///   • Implement IRequest&lt;TResponse&gt; where TResponse is the return type.
///   • Never modify state — no side effects.
///   • Can be cached safely.
///
/// Records are ideal for MediatR messages: they are immutable and get
/// value-based equality for free (useful for deduplication pipelines).
/// </summary>
public record GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>;
