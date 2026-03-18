using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CqrsDemo.Api.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Handler for GetAllProductsQuery.
///
/// MediatR automatically wires the query to this handler via the
/// IRequestHandler&lt;TRequest, TResponse&gt; interface — no manual registration needed.
///
/// CACHING STRATEGY:
///   1. Check the in-memory cache first.
///   2. On a cache miss, query the database and store the result.
///   3. Write commands (Create / Update / Delete) invalidate this cache entry
///      so stale data is never served.
/// </summary>
public class GetAllProductsQueryHandler(
    AppDbContext db,
    IMapper mapper,
    IMemoryCache cache) : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
{
    public async Task<IEnumerable<ProductDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        // Try to retrieve the cached result first.
        if (cache.TryGetValue(CacheKeys.AllProducts, out IEnumerable<ProductDto>? cached) && cached is not null)
        {
            return cached;
        }

        // Cache miss — hit the database.
        var products = await db.Products
            .AsNoTracking()               // Read-only query; skip change tracking for performance
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        var dtos = mapper.Map<IEnumerable<ProductDto>>(products);

        // Store in cache for 5 minutes. A sliding window resets on each read.
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .SetSlidingExpiration(TimeSpan.FromMinutes(2));

        cache.Set(CacheKeys.AllProducts, dtos, cacheOptions);

        return dtos;
    }
}
