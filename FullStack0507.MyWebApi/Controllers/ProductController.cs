using Asp.Versioning;
using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MySharedApplication.Wrappers;
using FullStack0507.MyWebApi.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading;

namespace FullStack0507.MyWebApi.Controllers;


//bueatifull url
//https://localhost:7004/Product/AddProduct
//DRY => Naming
[ApiVersion(1)]
[ApiController]
[Route("v{v:apiVersion}/[controller]/[action]")]
public class ProductController : ControllerBase
{
    //Design Pattern -> Resuable code
    //Dependancy Injection -> Pattern
    private readonly ISender _sender;

    private ILogger<ProductController> _logger;
    public ProductController(IProductService productService, ILogger<ProductController> logger, ISender sender)
    {
        _logger = logger;
        _sender = sender;
    }

    //Best practise
    //Method => action , service , api
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddProductCommand command, CancellationToken ct)
    {
        var result = Result.Success(await _sender.Send(command, ct));
        return Ok(result);
    }

    [HttpPut]
    public string Update(string description, string name)
    {
       

        return "";
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        //Cache Check

        //Db Check
        Product? result = _productService.GetById(id);
        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<Product> result = _productService.GetAll();
        return Ok(result);
    }
}
