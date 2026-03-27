using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Endpoints;
using CoreMesh.Result.Http;
using NetCoreAuth.Application.UseCase.Auth;

namespace NetCoreAuth.Api.Endpoints.Auth;

public class LoginEndpoint: IGroupedEndpoint<AuthGroupEndpoint>
{
    public void AddRoute(RouteGroupBuilder group)
    {
        group.MapPost("login",Handle)
            .Produces<ApiResponse<LoginResponse>>();
    }

    private static async Task<IResult> Handle(LoginCommand command, CancellationToken token, IDispatcher dispatcher)
    {
        var result = await dispatcher.Send(command, token);
        return result.ToHttpResult();
    }
}
