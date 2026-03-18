using MediatR;

namespace CqrsDemo.Api.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Command to remove a product by Id.
/// Returns true when deletion succeeded, false when the Id was not found.
/// Using bool avoids exceptions for the "not found" case — let the controller
/// decide the appropriate HTTP status code.
/// </summary>
public record DeleteProductCommand(int Id) : IRequest<bool>;
