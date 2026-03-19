using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.Commands.UpdateProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Mappings;
using CqrsDemo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CQRS.Tests.Commands;

public class UpdateProductCommandHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly UpdateProductCommandHandler _handler;

    public UpdateProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _mapper = new MapperConfiguration(c => c.AddProfile<ProductMappingProfile>()).CreateMapper();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _handler = new UpdateProductCommandHandler(_db, _mapper, _cache);
    }

    public void Dispose() => _db.Dispose();

    private async Task<Product> SeedProductAsync(
        string name = "Original", decimal price = 10m, int stock = 5, string category = "A")
    {
        var product = new Product
        {
            Name = name,
            Description = "Desc",
            Price = price,
            StockQuantity = stock,
            Category = category
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenProductNotFound()
    {
        var command = new UpdateProductCommand(99, "X", "Y", 1m, 1, "Z");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task Handle_ReturnsUpdatedDto_WhenProductExists()
    {
        var product = await SeedProductAsync();
        var command = new UpdateProductCommand(product.Id, "Updated", "New desc", 99m, 20, "NewCat");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.Name);
        Assert.Equal("New desc", result.Description);
        Assert.Equal(99m, result.Price);
        Assert.Equal(20, result.StockQuantity);
        Assert.Equal("NewCat", result.Category);
    }

    [Fact]
    public async Task Handle_PersistsChangesToDatabase()
    {
        var product = await SeedProductAsync(name: "Before", price: 5m);
        var command = new UpdateProductCommand(product.Id, "After", "D", 50m, 10, "B");

        await _handler.Handle(command, CancellationToken.None);

        var updated = await _db.Products.FindAsync(product.Id);
        Assert.Equal("After", updated!.Name);
        Assert.Equal(50m, updated.Price);
    }

    [Fact]
    public async Task Handle_DoesNotAlterDatabaseRowCount()
    {
        var product = await SeedProductAsync();
        var command = new UpdateProductCommand(product.Id, "X", "Y", 1m, 1, "Z");

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(1, _db.Products.Count());
    }

    [Fact]
    public async Task Handle_InvalidatesAllProductsCache()
    {
        var product = await SeedProductAsync();
        _cache.Set(CacheKeys.AllProducts, new List<ProductDto> { new() });
        var command = new UpdateProductCommand(product.Id, "X", "Y", 1m, 1, "Z");

        await _handler.Handle(command, CancellationToken.None);

        Assert.False(_cache.TryGetValue(CacheKeys.AllProducts, out _));
    }

    [Fact]
    public async Task Handle_InvalidatesPerItemCache()
    {
        var product = await SeedProductAsync();
        _cache.Set(CacheKeys.Product(product.Id), new ProductDto { Id = product.Id });
        var command = new UpdateProductCommand(product.Id, "X", "Y", 1m, 1, "Z");

        await _handler.Handle(command, CancellationToken.None);

        Assert.False(_cache.TryGetValue(CacheKeys.Product(product.Id), out _));
    }

    [Fact]
    public async Task Handle_DoesNotInvalidateCacheForOtherProducts()
    {
        var product = await SeedProductAsync();
        _cache.Set(CacheKeys.Product(999), new ProductDto { Id = 999 });
        var command = new UpdateProductCommand(product.Id, "X", "Y", 1m, 1, "Z");

        await _handler.Handle(command, CancellationToken.None);

        Assert.True(_cache.TryGetValue(CacheKeys.Product(999), out _));
    }
}
