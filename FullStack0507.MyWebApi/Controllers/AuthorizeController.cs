using Asp.Versioning;
using FullStack0507.MyApplication.Usecases.Authorization.Login;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FullStack0507.MyWebApi.Controllers;


[ApiVersion(1)]
[ApiController]
[Route("v{v:apiVersion}/[controller]/[action]")]
public class AuthorizeController : ControllerBase
{
    private readonly ISender _sender;

    private readonly ILogger<AuthorizeController> _logger;

    public AuthorizeController(ILogger<AuthorizeController> logger, ISender sender)
    {
        _logger = logger;
        _sender = sender;
    }

    [HttpPost]
    public  async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        Result<object> result = await _sender.Send(command, ct);
        return Ok(result);
    }
}
