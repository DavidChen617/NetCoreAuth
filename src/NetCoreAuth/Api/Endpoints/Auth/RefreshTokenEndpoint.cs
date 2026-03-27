using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Endpoints;
using CoreMesh.Result.Http;
using NetCoreAuth.Application.UseCase.Auth;

namespace NetCoreAuth.Api.Endpoints.Auth;

public class RefreshTokenEndpoint : IGroupedEndpoint<AuthGroupEndpoint>
{
    public void AddRoute(RouteGroupBuilder group)
    {
        group.MapPost("refresh-token", Handle)
            .Produces<ApiResponse<RefreshTokenResponse>>();
    }

    private static async Task<IResult> Handle(RefreshTokenCommand command, CancellationToken cancellationToken,
        IDispatcher dispatcher)
    {
        var result = await dispatcher.Send(command, cancellationToken);

        return result.ToHttpResult();
    }
}
