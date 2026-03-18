using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace CqrsDemo.Api.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Handles UpdateProductCommand:
///   1. Loads the existing entity (returns null if not found).
///   2. Uses AutoMapper's Map(source, destination) overload to apply only
///      the updated fields onto the tracked entity — EF detects the changes.
///   3. Saves changes.
///   4. Invalidates BOTH the list cache AND the per-item cache.
/// </summary>
public class UpdateProductCommandHandler(
    AppDbContext db,
    IMapper mapper,
    IMemoryCache cache) : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    public async Task<ProductDto?> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([request.Id], cancellationToken);

        if (product is null) return null;

        // Map(source, destination) updates the *existing tracked entity* in place.
        // This is important — we want EF to generate an UPDATE, not an INSERT.
        mapper.Map(request, product);

        await db.SaveChangesAsync(cancellationToken);

        // ── Cache invalidation ──────────────────────────────────────────────
        cache.Remove(CacheKeys.AllProducts);        // List is stale
        cache.Remove(CacheKeys.Product(request.Id)); // Per-item entry is stale

        return mapper.Map<ProductDto>(product);
    }
}
