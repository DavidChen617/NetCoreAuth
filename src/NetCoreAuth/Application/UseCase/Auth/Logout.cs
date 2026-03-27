using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Result;
using CoreMesh.Result.Extensions;
using NetCoreAuth.Application.Interfaces.IRepositories;

namespace NetCoreAuth.Application.UseCase.Auth;

public record LogoutCommand(Guid UserId) : IRequest<Result>;

public class LogoutHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand command,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var refreshToken = await refreshTokenRepository.FindByUserIdAsync(command.UserId, cancellationToken);

        if (refreshToken is not null)
        {
            refreshToken.RevokeToken();
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.NoContent();
    }
}
