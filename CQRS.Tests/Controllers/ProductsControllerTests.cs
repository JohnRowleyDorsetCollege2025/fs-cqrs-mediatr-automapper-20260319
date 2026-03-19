using Xunit;
using CqrsDemo.Api.Controllers;
using CqrsDemo.Api.Features.Products.Commands.CreateProduct;
using CqrsDemo.Api.Features.Products.Commands.DeleteProduct;
using CqrsDemo.Api.Features.Products.Commands.UpdateProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Queries.GetAllProducts;
using CqrsDemo.Api.Features.Products.Queries.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CQRS.Tests.Controllers;

/// <summary>
/// Unit tests for ProductsController.
///
/// The controller has no business logic — its only job is to dispatch
/// MediatR messages and map results to HTTP responses. So we mock ISender
/// and verify the correct status codes and payloads are returned.
/// </summary>
public class ProductsControllerTests
{
    private readonly Mock<ISender> _sender = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController(_sender.Object);
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsOk_WithProductList()
    {
        var products = new List<ProductDto>
        {
            new() { Id = 1, Name = "Widget", Price = 9.99m },
            new() { Id = 2, Name = "Gadget", Price = 19.99m }
        };

        _sender
            .Setup(s => s.Send(It.IsAny<GetAllProductsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(products, ok.Value);
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WithEmptyList()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<GetAllProductsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<ProductDto>());

        var result = await _controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Empty((IEnumerable<ProductDto>)ok.Value!);
    }

    // ── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_WhenProductExists_ReturnsOk()
    {
        var dto = new ProductDto { Id = 1, Name = "Widget", Price = 9.99m };

        _sender
            .Setup(s => s.Send(It.Is<GetProductByIdQuery>(q => q.Id == 1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetById(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenProductDoesNotExist_ReturnsNotFound()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<GetProductByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        var result = await _controller.GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_SendsQueryWithCorrectId()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<GetProductByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        await _controller.GetById(42, CancellationToken.None);

        _sender.Verify(s => s.Send(It.Is<GetProductByIdQuery>(q => q.Id == 42), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithNewProduct()
    {
        var dto = new ProductDto { Id = 5, Name = "Widget", Price = 9.99m };

        _sender
            .Setup(s => s.Send(It.IsAny<CreateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var request = new CreateProductRequest
        {
            Name = "Widget",
            Description = "A fine widget",
            Price = 9.99m,
            StockQuantity = 100,
            Category = "Gadgets"
        };

        var result = await _controller.Create(request, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(ProductsController.GetById), created.ActionName);
        Assert.Equal(dto.Id, ((dynamic)created.RouteValues!["id"]!));
        Assert.Equal(dto, created.Value);
    }

    [Fact]
    public async Task Create_SendsCommandWithRequestValues()
    {
        var dto = new ProductDto { Id = 1 };
        _sender
            .Setup(s => s.Send(It.IsAny<CreateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var request = new CreateProductRequest
        {
            Name = "Widget",
            Description = "Desc",
            Price = 4.99m,
            StockQuantity = 50,
            Category = "Tools"
        };

        await _controller.Create(request, CancellationToken.None);

        _sender.Verify(s => s.Send(
            It.Is<CreateProductCommand>(c =>
                c.Name == request.Name &&
                c.Description == request.Description &&
                c.Price == request.Price &&
                c.StockQuantity == request.StockQuantity &&
                c.Category == request.Category),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_WhenProductExists_ReturnsOkWithUpdatedProduct()
    {
        var dto = new ProductDto { Id = 1, Name = "Updated Widget" };

        _sender
            .Setup(s => s.Send(It.IsAny<UpdateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var request = new UpdateProductRequest { Name = "Updated Widget", Price = 14.99m, StockQuantity = 20, Category = "Gadgets" };

        var result = await _controller.Update(1, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task Update_WhenProductDoesNotExist_ReturnsNotFound()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<UpdateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        var request = new UpdateProductRequest { Name = "Ghost" };

        var result = await _controller.Update(99, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_SendsCommandWithCorrectIdAndValues()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<UpdateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        var request = new UpdateProductRequest
        {
            Name = "New Name",
            Description = "New Desc",
            Price = 29.99m,
            StockQuantity = 5,
            Category = "Parts"
        };

        await _controller.Update(7, request, CancellationToken.None);

        _sender.Verify(s => s.Send(
            It.Is<UpdateProductCommand>(c =>
                c.Id == 7 &&
                c.Name == request.Name &&
                c.Price == request.Price),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_WhenProductDeleted_ReturnsNoContent()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<DeleteProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Delete(1, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenProductDoesNotExist_ReturnsNotFound()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<DeleteProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Delete(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_SendsCommandWithCorrectId()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<DeleteProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _controller.Delete(3, CancellationToken.None);

        _sender.Verify(s => s.Send(
            It.Is<DeleteProductCommand>(c => c.Id == 3),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
