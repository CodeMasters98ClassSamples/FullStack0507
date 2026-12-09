using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.UpdateProduct;

/// <summary>
/// Command: updates the editable fields of an existing product.
/// Answers the id of the updated product so the caller does not need a second round trip.
/// </summary>
public sealed record UpdateProductCommand : IRequest<Result<int>>
{
    public int Id { get; init; }
    public decimal Price { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Barcode { get; init; } = string.Empty;
}