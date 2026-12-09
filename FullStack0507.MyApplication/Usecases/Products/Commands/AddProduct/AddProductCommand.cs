using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;

/// <summary>
/// Command: creates a product and answers the id of the new row
/// wrapped in the Result pattern (Success / Failure + Http status).
/// </summary>
public sealed record AddProductCommand : IRequest<Result<int>>
{
    public decimal Price { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Barcode { get; init; } = string.Empty;
}
