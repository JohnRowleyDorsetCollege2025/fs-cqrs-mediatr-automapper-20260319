using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace CqrsDemo.Api.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Handles DeleteProductCommand:
///   1. Looks up the entity.
///   2. If found, removes it and saves.
///   3. Invalidates both the list and per-item cache entries.
///   4. Returns true/false so the controller can respond with 204 or 404.
/// </summary>
public class DeleteProductCommandHandler(
    AppDbContext db,
    IMemoryCache cache) : IRequestHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([request.Id], cancellationToken);

        if (product is null) return false;

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);

        // ── Cache invalidation ──────────────────────────────────────────────
        cache.Remove(CacheKeys.AllProducts);
        cache.Remove(CacheKeys.Product(request.Id));

        return true;
    }
}
