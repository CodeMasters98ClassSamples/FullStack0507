using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using System.Net;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<int>>
{
    private readonly IProductService _productService;

    public UpdateProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public Task<Result<int>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Product? product = _productService.GetById(request.Id);
        if (product is null)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductNotFound, HttpStatusCode.NotFound));
        }

        string barcode = request.Barcode.Trim();
        Product? productWithSameBarcode = _productService.GetByBarcode(barcode);
        if (productWithSameBarcode is not null && productWithSameBarcode.Id != product.Id)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductAlreadyExists, HttpStatusCode.Conflict));
        }

        //The domain owns the invariants: Update validates and re-creates the Price value object.
        product.Update(request.Name.Trim(), request.Description.Trim(), request.Price, barcode);

        bool isUpdated = _productService.Update(product);
        if (!isUpdated)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductNotFound, HttpStatusCode.NotFound));
        }

        return Task.FromResult(Result.Success(product.Id, HttpStatusCode.OK, "محصول با موفقیت ویرایش شد."));
    }
}