using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;

namespace CqrsDemo.Api.Features.Products.Queries.GetProductById;

/// <summary>
/// Query to fetch a single product by its primary key.
/// Returns null (via ProductDto?) when the product does not exist,
/// which lets the controller return 404 cleanly.
/// </summary>
public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;
