using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using System.Net;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.DeleteProduct;

internal sealed class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<int>>
{
    private readonly IProductService _productService;

    public DeleteProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public Task<Result<int>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Product? product = _productService.GetById(request.Id);
        if (product is null)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductNotFound, HttpStatusCode.NotFound));
        }

        product.Delete();

        bool isDeleted = _productService.Update(product);
        if (!isDeleted)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductNotFound, HttpStatusCode.NotFound));
        }

        return Task.FromResult(Result.Success(product.Id, HttpStatusCode.OK, "محصول با موفقیت حذف شد."));
    }
}