using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Authorization.Login;

public class LoginCommand : IRequest<Result<object>>
{
    public string UserName { get; set; }
    public string Password { get; set; }
}
