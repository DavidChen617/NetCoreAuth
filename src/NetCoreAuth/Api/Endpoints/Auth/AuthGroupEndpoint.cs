using CoreMesh.Endpoints;

namespace NetCoreAuth.Api.Endpoints.Auth;

public class AuthGroupEndpoint: IGroupEndpoint
{
    public void Configure(RouteGroupBuilder group)
    {
        group.WithTags("Auth");
    }

    public string GroupPrefix { get; } = "api/auth";
}
