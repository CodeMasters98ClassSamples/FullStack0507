using FullStack0507.MySharedApplication.Wrappers;
using MediatR;

namespace FullStack0507.MyApplication.Usecases.Authorization.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<object>>
{
    public Task<Result<object>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        //Check with database!!!

        throw new NotImplementedException();
    }
}
