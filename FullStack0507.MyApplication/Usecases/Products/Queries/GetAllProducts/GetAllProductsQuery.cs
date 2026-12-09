using FullStack0507.MyApplication.Usecases.Products.Queries.GetProductById;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Queries.GetAllProducts;

/// <summary>
/// Query: paginated list of the products that are not soft deleted.
/// The page metadata travels inside <see cref="PagedResponse{T}"/>.
/// </summary>
/// <param name="PageNumber">1 based page number.</param>
/// <param name="PageSize">Number of rows per page (200 max, so one call cannot drain the table).</param>
/// <param name="Search">Optional filter on the name / barcode.</param>
public sealed record GetAllProductsQuery(int PageNumber = 1, int PageSize = 20, string? Search = null)
    : IRequest<Result<PagedResponse<ProductResponse>>>
{
    public const int MaxPageSize = 200;

    public int SafePageNumber => PageNumber < 1 ? 1 : PageNumber;

    public int SafePageSize => PageSize switch
    {
        < 1 => 20,
        > MaxPageSize => MaxPageSize,
        _ => PageSize
    };
}