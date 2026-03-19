using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Mappings;
using CqrsDemo.Api.Features.Products.Queries.GetAllProducts;
using CqrsDemo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CQRS.Tests.Queries;

public class GetAllProductsQueryHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly GetAllProductsQueryHandler _handler;

    public GetAllProductsQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _mapper = new MapperConfiguration(c => c.AddProfile<ProductMappingProfile>()).CreateMapper();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _handler = new GetAllProductsQueryHandler(_db, _mapper, _cache);
    }

    public void Dispose() => _db.Dispose();

    private async Task SeedAsync(params string[] names)
    {
        foreach (var name in names)
        {
            _db.Products.Add(new Product
            {
                Name = name,
                Description = "Desc",
                Price = 9.99m,
                StockQuantity = 1,
                Category = "Test"
            });
        }
        await _db.SaveChangesAsync();
    }

    [Fact]
    public async Task Handle_ReturnsAllProducts_OnCacheMiss()
    {
        await SeedAsync("Alpha", "Beta");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task Handle_ReturnsEmptyList_WhenNoProducts()
    {
        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ReturnsProductsOrderedByName()
    {
        await SeedAsync("Zebra", "Alpha", "Mango");

        var result = (await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None)).ToList();

        Assert.Equal("Alpha", result[0].Name);
        Assert.Equal("Mango", result[1].Name);
        Assert.Equal("Zebra", result[2].Name);
    }

    [Fact]
    public async Task Handle_ReturnsCachedResult_OnCacheHit()
    {
        var cached = new List<ProductDto> { new() { Id = 42, Name = "Cached" } };
        _cache.Set(CacheKeys.AllProducts, (IEnumerable<ProductDto>)cached);

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(42, result.First().Id);
    }

    [Fact]
    public async Task Handle_DoesNotHitDatabase_OnCacheHit()
    {
        // Seed DB with a product
        await SeedAsync("RealProduct");

        // Override with a different cached list
        var cached = new List<ProductDto> { new() { Id = 999, Name = "FromCache" } };
        _cache.Set(CacheKeys.AllProducts, (IEnumerable<ProductDto>)cached);

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        // Should return the cached list, not the DB row
        Assert.Equal(999, result.First().Id);
    }

    [Fact]
    public async Task Handle_PopulatesCache_AfterDatabaseQuery()
    {
        await SeedAsync("Widget");

        await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        Assert.True(_cache.TryGetValue(CacheKeys.AllProducts, out IEnumerable<ProductDto>? cached));
        Assert.NotNull(cached);
        Assert.Single(cached!);
    }

    [Fact]
    public async Task Handle_ReturnsMappedDtos_WithCorrectFields()
    {
        _db.Products.Add(new Product
        {
            Name = "Test Product",
            Description = "A description",
            Price = 29.99m,
            StockQuantity = 15,
            Category = "Electronics"
        });
        await _db.SaveChangesAsync();

        var result = (await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None)).Single();

        Assert.Equal("Test Product", result.Name);
        Assert.Equal(29.99m, result.Price);
        Assert.Equal(15, result.StockQuantity);
        Assert.Equal("Electronics", result.Category);
    }
}
