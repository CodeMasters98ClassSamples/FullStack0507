using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Queries.GetProductById;

/// <summary>
/// Query: reads a single product and answers a projection (not the entity itself),
/// so the presentation layer never depends on the domain model.
/// </summary>
public sealed record GetProductByIdQuery(int Id) : IRequest<Result<ProductResponse>>;

public sealed record ProductResponse(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    string Barcode,
    DateTime? DeletedAt);
