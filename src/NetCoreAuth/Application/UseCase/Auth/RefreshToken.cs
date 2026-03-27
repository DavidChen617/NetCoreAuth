using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Result;
using CoreMesh.Result.Extensions;
using NetCoreAuth.Application.Interfaces;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Application.UseCase.Auth;

public record RefreshTokenCommand(
    Guid UserId,
    string RefreshToken) : IRequest<Result<RefreshTokenResponse>>;

public record RefreshTokenResponse(string AccessToken, string RefreshToken);

public class RefreshTokenHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    ITokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand command,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var user = await userRepository.FindByIdAsync(command.UserId, cancellationToken);

        if (user is null)
            return Result<RefreshTokenResponse>.NotFound(new Error("USER_NOT_FOUND", "User not found"));

        var dbRefreshToken = await refreshTokenRepository.FindByTokenAsync(command.RefreshToken, cancellationToken);

        if (dbRefreshToken is null || dbRefreshToken.IsRevoked || dbRefreshToken.ExpiresAt < DateTime.UtcNow)
            return Result<RefreshTokenResponse>.BadRequest(new Error("INVALID_REFRESH_TOKEN", "Invalid refresh token"));

        dbRefreshToken.RevokeToken();
        
        var accessToken = tokenGenerator.GenerateAccessToken(user.Id, user.Email.Value, user.Role);
        var refreshToken = tokenGenerator.GenerateRefreshToken();

        await refreshTokenRepository.AddAsync(RefreshToken.Create(user.Id, refreshToken, DateTime.UtcNow.AddDays(7)),
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RefreshTokenResponse>.Ok(new RefreshTokenResponse(accessToken, refreshToken));
    }
}
