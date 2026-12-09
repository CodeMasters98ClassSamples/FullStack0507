using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using System;
using System.Net;

namespace FullStack0507.MyApplication.Usecases.Products.Queries.GetProductById;

internal sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
    private readonly IProductService _productService;
    private readonly AppDbContext _appDbContext;
    public GetProductByIdQueryHandler(IProductService productService, AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
        _productService = productService;
    }

    public Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        Product? product = _productService.GetById(request.Id);
        if (product is null)
        {
            return Task.FromResult(Result.Failure<ProductResponse>(Error.ProductNotFound, HttpStatusCode.NotFound));
        }

        ProductResponse response = new(
            product.Id,
            product.Name,
            product.Description,
            product.Price.Value,
            product.Price.Currency,
            product.Barcode,
            product.DeletedAt);

        return Task.FromResult(Result.Success(response));
    }
}
