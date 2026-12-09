using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using System.Net;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;

internal sealed class AddproductCommandHandler : IRequestHandler<AddProductCommand, Result<int>>
{
    private readonly IProductService _productService;
    public AddproductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public Task<Result<int>> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        //Business rule that needs the database -> lives in the handler, not in the validator.
        string barcode = request.Barcode.Trim();
        Product? existingProduct = _productService.GetByBarcode(barcode);
        if (existingProduct is not null)
        {
            return Task.FromResult(Result.Failure<int>(Error.ProductAlreadyExists, HttpStatusCode.Conflict));
        }

        //Domain guards (invariants) still throw; the global exception handler turns them into 500,
        //while the expected failures above are returned as a Result.
        Product product = Product.Add(request.Name.Trim(), request.Description.Trim(), request.Price, barcode);

        int productId = _productService.Add(product);

        return Task.FromResult(Result.Success(productId, HttpStatusCode.Created, "محصول با موفقیت ثبت شد."));
    }
}
