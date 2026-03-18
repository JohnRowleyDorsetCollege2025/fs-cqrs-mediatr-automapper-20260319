using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace CqrsDemo.Api.Features.Products.Queries.GetProductById;

/// <summary>
/// Fetches a single product, using per-item caching.
/// Each product has its own cache slot (keyed by Id) so a busy item stays
/// cached even while the full list entry is invalidated.
/// </summary>
public class GetProductByIdQueryHandler(
    AppDbContext db,
    IMapper mapper,
    IMemoryCache cache) : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Product(request.Id);

        if (cache.TryGetValue(cacheKey, out ProductDto? cached))
        {
            return cached; // May be null if we previously cached a "not found"
        }

        var product = await db.Products.FindAsync([request.Id], cancellationToken);

        var dto = product is null ? null : mapper.Map<ProductDto>(product);

        // Cache for 10 minutes (individual items are cheaper to cache longer).
        cache.Set(cacheKey, dto, TimeSpan.FromMinutes(10));

        return dto;
    }
}
