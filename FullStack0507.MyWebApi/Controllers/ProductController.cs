using Asp.Versioning;
using FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;
using FullStack0507.MyApplication.Usecases.Products.Commands.DeleteProduct;
using FullStack0507.MyApplication.Usecases.Products.Commands.UpdateProduct;
using FullStack0507.MyApplication.Usecases.Products.Queries.GetAllProducts;
using FullStack0507.MyApplication.Usecases.Products.Queries.GetProductById;
using FullStack0507.MySharedApplication.Wrappers;
using FullStack0507.MySharedPresentation.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullStack0507.MyWebApi.Controllers;


//bueatifull url
//https://localhost:7004/v1/Product/Add
//DRY => Naming
[ApiVersion(1)]
[ApiController]
[Route("v{v:apiVersion}/[controller]/[action]")]
public class ProductController : ControllerBase
{
    //Design Pattern -> Resuable code
    //Dependancy Injection -> Pattern
    //CQRS: the controller only sends commands / queries, no business logic and no DbContext here.
    private readonly ISender _sender;

    private readonly ILogger<ProductController> _logger;

    public ProductController(ILogger<ProductController> logger, ISender sender)
    {
        _logger = logger;
        _sender = sender;
    }

    //Best practise
    //Method => action , service , api
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddProductCommand command, CancellationToken ct)
    {
        Result<int> result = await _sender.Send(command, ct);
        return result.ToActionResult(this);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProductCommand command, CancellationToken ct)
    {
        Result<int> result = await _sender.Send(command, ct);
        //return BadRequest();
        return Unauthorized();
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        Result<int> result = await _sender.Send(new DeleteProductCommand(id), ct);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        //Cache Check

        //Db Check -> handler
        Result<ProductResponse> result = await _sender.Send(new GetProductByIdQuery(id), ct);
        return result.ToActionResult(this);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        Result<PagedResponse<ProductResponse>> result =
            await _sender.Send(new GetAllProductsQuery(pageNumber, pageSize, search), ct);

        return result.ToActionResult(this);
    }
}
