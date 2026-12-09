using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyApplication.Usecases.Products.Queries.GetProductById;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Queries.GetAllProducts;

internal sealed class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<PagedResponse<ProductResponse>>>
{
    private readonly IProductService _productService;

    public GetAllProductsQueryHandler(IProductService productService)
    {
        _productService = productService;
    }

    public Task<Result<PagedResponse<ProductResponse>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        //Db
        IEnumerable<Product> products = _productService.GetAll()
            .Where(product => !product.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string search = request.Search.Trim();
            products = products.Where(product =>
                product.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.Barcode.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        List<Product> filtered = products.ToList();

        //Paging is applied after filtering, so the total count is the real number of matches.
        List<ProductResponse> items = filtered
            .OrderByDescending(product => product.Id)
            .Skip((request.SafePageNumber - 1) * request.SafePageSize)
            .Take(request.SafePageSize)
            .Select(product => new ProductResponse(
                product.Id,
                product.Name,
                product.Description,
                product.Price.Value,
                product.Price.Currency,
                product.Barcode,
                product.DeletedAt))
            .ToList();

        PagedResponse<ProductResponse> page = new(items, request.SafePageNumber, request.SafePageSize, filtered.Count);

        return Task.FromResult(Result.Success(page));
    }
}