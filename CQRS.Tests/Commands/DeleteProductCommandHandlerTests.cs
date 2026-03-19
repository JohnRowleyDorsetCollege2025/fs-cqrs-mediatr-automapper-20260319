using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.Commands.DeleteProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CQRS.Tests.Commands;

public class DeleteProductCommandHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly DeleteProductCommandHandler _handler;

    public DeleteProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _cache = new MemoryCache(new MemoryCacheOptions());
        _handler = new DeleteProductCommandHandler(_db, _cache);
    }

    public void Dispose() => _db.Dispose();

    private async Task<Product> SeedProductAsync()
    {
        var product = new Product
        {
            Name = "Widget",
            Description = "Desc",
            Price = 9.99m,
            StockQuantity = 10,
            Category = "Tools"
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    [Fact]
    public async Task Handle_ReturnsFalse_WhenProductNotFound()
    {
        var result = await _handler.Handle(new DeleteProductCommand(99), CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task Handle_ReturnsTrue_WhenProductDeleted()
    {
        var product = await SeedProductAsync();

        var result = await _handler.Handle(new DeleteProductCommand(product.Id), CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task Handle_RemovesProductFromDatabase()
    {
        var product = await SeedProductAsync();

        await _handler.Handle(new DeleteProductCommand(product.Id), CancellationToken.None);

        Assert.Equal(0, _db.Products.Count());
    }

    [Fact]
    public async Task Handle_LeavesOtherProductsIntact()
    {
        var keep = await SeedProductAsync();
        var toDelete = new Product { Name = "Delete Me", Description = "D", Price = 1m, StockQuantity = 1, Category = "X" };
        _db.Products.Add(toDelete);
        await _db.SaveChangesAsync();

        await _handler.Handle(new DeleteProductCommand(toDelete.Id), CancellationToken.None);

        Assert.Equal(1, _db.Products.Count());
        Assert.NotNull(await _db.Products.FindAsync(keep.Id));
    }

    [Fact]
    public async Task Handle_InvalidatesAllProductsCache()
    {
        var product = await SeedProductAsync();
        _cache.Set(CacheKeys.AllProducts, new List<ProductDto> { new() });

        await _handler.Handle(new DeleteProductCommand(product.Id), CancellationToken.None);

        Assert.False(_cache.TryGetValue(CacheKeys.AllProducts, out _));
    }

    [Fact]
    public async Task Handle_InvalidatesPerItemCache()
    {
        var product = await SeedProductAsync();
        _cache.Set(CacheKeys.Product(product.Id), new ProductDto { Id = product.Id });

        await _handler.Handle(new DeleteProductCommand(product.Id), CancellationToken.None);

        Assert.False(_cache.TryGetValue(CacheKeys.Product(product.Id), out _));
    }

    [Fact]
    public async Task Handle_DoesNotChangeDatabaseOnMiss()
    {
        await SeedProductAsync();

        await _handler.Handle(new DeleteProductCommand(99), CancellationToken.None);

        Assert.Equal(1, _db.Products.Count());
    }
}
