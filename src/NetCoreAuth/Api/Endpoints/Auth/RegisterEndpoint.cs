using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Endpoints;
using CoreMesh.Result.Http;
using NetCoreAuth.Application.UseCase.Auth;

namespace NetCoreAuth.Api.Endpoints.Auth;

public class RegisterEndpoint : IGroupedEndpoint<AuthGroupEndpoint>
{
    public void AddRoute(RouteGroupBuilder group)
    {
        group.MapPost("register", Handle)
            .Produces<ApiResponse<RegisterResponse>>();
    }

    private static async Task<IResult> Handle(RegisterCommand command, CancellationToken token, IDispatcher dispatcher)
    {
        var result = await dispatcher.Send(command, token);

        return result.ToHttpResult();
    }
}
