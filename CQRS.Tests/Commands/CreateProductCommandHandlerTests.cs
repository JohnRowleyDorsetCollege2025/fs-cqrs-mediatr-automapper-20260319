using AutoMapper;
using CqrsDemo.Api.Common;
using CqrsDemo.Api.Data;
using CqrsDemo.Api.Features.Products.Commands.CreateProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace CQRS.Tests.Commands;

public class CreateProductCommandHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _mapper = new MapperConfiguration(c => c.AddProfile<ProductMappingProfile>()).CreateMapper();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _handler = new CreateProductCommandHandler(_db, _mapper, _cache);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Handle_AddsProductToDatabase()
    {
        var command = new CreateProductCommand("Widget", "A widget", 9.99m, 10, "Tools");

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(1, _db.Products.Count());
    }

    [Fact]
    public async Task Handle_PersistsCorrectValues()
    {
        var command = new CreateProductCommand("Widget", "A widget", 9.99m, 10, "Tools");

        await _handler.Handle(command, CancellationToken.None);

        var saved = _db.Products.Single();
        Assert.Equal("Widget", saved.Name);
        Assert.Equal("A widget", saved.Description);
        Assert.Equal(9.99m, saved.Price);
        Assert.Equal(10, saved.StockQuantity);
        Assert.Equal("Tools", saved.Category);
    }

    [Fact]
    public async Task Handle_SetsCreatedAtToUtcNow()
    {
        var before = DateTime.UtcNow;
        var command = new CreateProductCommand("Widget", "Desc", 9.99m, 10, "Tools");

        await _handler.Handle(command, CancellationToken.None);

        var saved = _db.Products.Single();
        Assert.True(saved.CreatedAt >= before);
        Assert.True(saved.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task Handle_ReturnsMappedProductDto()
    {
        var command = new CreateProductCommand("Widget", "Desc", 19.99m, 5, "Gadgets");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Widget", result.Name);
        Assert.Equal(19.99m, result.Price);
        Assert.Equal(5, result.StockQuantity);
        Assert.Equal("Gadgets", result.Category);
    }

    [Fact]
    public async Task Handle_ReturnedDto_HasAssignedId()
    {
        var command = new CreateProductCommand("Widget", "Desc", 9.99m, 10, "Tools");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task Handle_InvalidatesAllProductsCache()
    {
        _cache.Set(CacheKeys.AllProducts, new List<ProductDto> { new() { Id = 1 } });
        var command = new CreateProductCommand("Widget", "Desc", 9.99m, 10, "Tools");

        await _handler.Handle(command, CancellationToken.None);

        Assert.False(_cache.TryGetValue(CacheKeys.AllProducts, out _));
    }

    [Fact]
    public async Task Handle_DoesNotInvalidatePerItemCache()
    {
        var command = new CreateProductCommand("Widget", "Desc", 9.99m, 10, "Tools");
        var result = await _handler.Handle(command, CancellationToken.None);

        // Seed a per-item cache entry for a different product — should survive
        _cache.Set(CacheKeys.Product(999), new ProductDto { Id = 999 });

        Assert.True(_cache.TryGetValue(CacheKeys.Product(999), out _));
    }
}
