using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.DeleteProduct;

/// <summary>
/// Command: soft deletes a product (the row is kept and only flagged),
/// so the order details that reference it stay readable.
/// </summary>
public sealed record DeleteProductCommand(int Id) : IRequest<Result<int>>;