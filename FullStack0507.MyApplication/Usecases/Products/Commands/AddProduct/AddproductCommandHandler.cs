using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;

internal sealed class AddproductCommandHandler : IRequestHandler<AddProductCommand, int>
{
    private readonly IProductService _productService;
    public AddproductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public Task<int> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        Product product = Product.Add(request.name, request.description, request.price, request.barcode);
        var productId = _productService.Add(product);
        return productId;
    }
}
