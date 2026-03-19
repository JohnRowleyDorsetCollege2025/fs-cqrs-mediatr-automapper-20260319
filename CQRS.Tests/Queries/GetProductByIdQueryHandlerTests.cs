using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Mappings;
using CqrsDemo.Api.Features.Products.Queries.GetProductById;
using CqrsDemo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CQRS.Tests.Queries;

public class GetProductByIdQueryHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _mapper = new MapperConfiguration(c => c.AddProfile<ProductMappingProfile>()).CreateMapper();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _handler = new GetProductByIdQueryHandler(_db, _mapper, _cache);
    }

    public void Dispose() => _db.Dispose();

    private async Task<Product> SeedProductAsync()
    {
        var product = new Product
        {
            Name = "Widget",
            Description = "A widget",
            Price = 9.99m,
            StockQuantity = 10,
            Category = "Tools"
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    [Fact]
    public async Task Handle_ReturnsMappedDto_WhenProductExists()
    {
        var product = await SeedProductAsync();

        var result = await _handler.Handle(new GetProductByIdQuery(product.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Widget", result.Name);
        Assert.Equal(9.99m, result.Price);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenProductNotFound()
    {
        var result = await _handler.Handle(new GetProductByIdQuery(99), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task Handle_ReturnsCachedDto_OnCacheHit()
    {
        var cachedDto = new ProductDto { Id = 7, Name = "Cached" };
        _cache.Set(CacheKeys.Product(7), cachedDto);

        var result = await _handler.Handle(new GetProductByIdQuery(7), CancellationToken.None);

        Assert.Equal(7, result!.Id);
        Assert.Equal("Cached", result.Name);
    }

    [Fact]
    public async Task Handle_DoesNotHitDatabase_OnCacheHit()
    {
        var product = await SeedProductAsync();

        // Override the cache with different data
        var overridden = new ProductDto { Id = product.Id, Name = "FromCache" };
        _cache.Set(CacheKeys.Product(product.Id), overridden);

        var result = await _handler.Handle(new GetProductByIdQuery(product.Id), CancellationToken.None);

        Assert.Equal("FromCache", result!.Name);
    }

    [Fact]
    public async Task Handle_PopulatesCache_WhenProductFound()
    {
        var product = await SeedProductAsync();

        await _handler.Handle(new GetProductByIdQuery(product.Id), CancellationToken.None);

        Assert.True(_cache.TryGetValue(CacheKeys.Product(product.Id), out ProductDto? cached));
        Assert.NotNull(cached);
        Assert.Equal(product.Id, cached!.Id);
    }

    [Fact]
    public async Task Handle_CachesNull_WhenProductNotFound()
    {
        // First call — cache miss, DB miss
        await _handler.Handle(new GetProductByIdQuery(99), CancellationToken.None);

        // The cache entry should exist (with a null value) so subsequent calls skip the DB
        Assert.True(_cache.TryGetValue(CacheKeys.Product(99), out ProductDto? cached));
        Assert.Null(cached);
    }

    [Fact]
    public async Task Handle_ReturnsMappedFields_Correctly()
    {
        _db.Products.Add(new Product
        {
            Name = "Gadget",
            Description = "A gadget",
            Price = 49.99m,
            StockQuantity = 25,
            Category = "Electronics",
            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
        await _db.SaveChangesAsync();
        var id = _db.Products.Single().Id;

        var result = await _handler.Handle(new GetProductByIdQuery(id), CancellationToken.None);

        Assert.Equal("Gadget", result!.Name);
        Assert.Equal("A gadget", result.Description);
        Assert.Equal(49.99m, result.Price);
        Assert.Equal(25, result.StockQuantity);
        Assert.Equal("Electronics", result.Category);
    }
}
