using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Models;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace CqrsDemo.Api.Features.Products.Commands.CreateProduct;

/// <summary>
/// Handles CreateProductCommand:
///   1. Maps the command to a new Product entity via AutoMapper.
///   2. Persists it to the in-memory database.
///   3. Invalidates the "all products" cache so the next list query reflects
///      the new item.
///   4. Returns the newly created product as a DTO.
/// </summary>
public class CreateProductCommandHandler(
    AppDbContext db,
    IMapper mapper,
    IMemoryCache cache) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        // AutoMapper translates the command's properties onto a new Product.
        var product = mapper.Map<Product>(request);
        product.CreatedAt = DateTime.UtcNow;  // Set server-side timestamp

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        // ── Cache invalidation ──────────────────────────────────────────────
        // The list cache is now stale — remove it so the next read hits the DB.
        cache.Remove(CacheKeys.AllProducts);

        return mapper.Map<ProductDto>(product);
    }
}
