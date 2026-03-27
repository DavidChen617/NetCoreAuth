using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Endpoints;
using CoreMesh.Result.Http;
using NetCoreAuth.Application.UseCase.Auth;

namespace NetCoreAuth.Api.Endpoints.Auth;

public class LogoutEndpoint : IGroupedEndpoint<AuthGroupEndpoint>
{
    public void AddRoute(RouteGroupBuilder group)
    {
        group.MapPost("logout", Handle)
            .Produces<ApiResponse>();
    }

    private static async Task<IResult> Handle(LogoutCommand command, CancellationToken token, IDispatcher dispatcher)
    {
        var result = await dispatcher.Send(command, token);

        return result.ToHttpResult();
    }
}
