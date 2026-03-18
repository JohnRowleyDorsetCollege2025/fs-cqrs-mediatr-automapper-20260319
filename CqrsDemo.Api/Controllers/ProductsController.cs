using CqrsDemo.Api.Features.Products.Commands.CreateProduct;
using CqrsDemo.Api.Features.Products.Commands.DeleteProduct;
using CqrsDemo.Api.Features.Products.Commands.UpdateProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Features.Products.Queries.GetAllProducts;
using CqrsDemo.Api.Features.Products.Queries.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsDemo.Api.Controllers;

/// <summary>
/// REST controller for the Products resource.
///
/// Notice how thin this controller is — it has NO business logic.
/// Its only jobs are:
///   1. Accept the HTTP request and parse inputs.
///   2. Construct the appropriate MediatR command/query.
///   3. Dispatch it via ISender and return an HTTP response.
///
/// This separation means the same commands/queries can be reused from
/// SignalR hubs, background jobs, or tests without touching the controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController(ISender sender) : ControllerBase
{
    // ── Queries (Read) ──────────────────────────────────────────────────────

    /// <summary>GET /api/products — returns all products (cached).</summary>
    [HttpGet]
    [ProducesResponseType<IEnumerable<ProductDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await sender.Send(new GetAllProductsQuery(), ct);
        return Ok(result);
    }

    /// <summary>GET /api/products/{id} — returns a single product or 404.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await sender.Send(new GetProductByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // ── Commands (Write) ────────────────────────────────────────────────────

    /// <summary>POST /api/products — creates a new product.</summary>
    [HttpPost]
    [ProducesResponseType<ProductDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        // Map the HTTP request DTO to a MediatR command and dispatch.
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Category);

        var created = await sender.Send(command, ct);

        // 201 Created with a Location header pointing at the new resource.
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>PUT /api/products/{id} — replaces a product's data or 404.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Category);

        var updated = await sender.Send(command, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>DELETE /api/products/{id} — deletes a product or 404.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await sender.Send(new DeleteProductCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}
