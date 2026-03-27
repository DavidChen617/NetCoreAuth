using NetCoreAuth.Domain.Aggregates.User;

namespace NetCoreAuth.Application.Interfaces;

public interface ITokenGenerator
{
    string GenerateAccessToken(Guid userId, string email, Role role);
    string GenerateRefreshToken();
}
