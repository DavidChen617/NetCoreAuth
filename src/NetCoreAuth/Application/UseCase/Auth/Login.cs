using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Result;
using CoreMesh.Result.Extensions;
using CoreMesh.Validation.Abstractions;
using CoreMesh.Validation.Abstractions.Extensions;
using NetCoreAuth.Application.Interfaces;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Application.UseCase.Auth;

public record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>, IValidatable<LoginCommand>
{
    public void ConfigureValidateRules(IValidationBuilder<LoginCommand> builder)
    {
        builder.For(x => x.Email)
            .NotEmpty("email can not be empty!")
            .NotNull("email can not be empty!");
    }
}

public record LoginResponse(Guid UserId, string Token, string RefreshToken);

public class LoginHandler(
    IValidator validator,
    IUserRepository userRepository,
    IPasswordHasher hasher,
    IUserAuthProviderRepository userAuthProviderRepository,
    IRefreshTokenRepository refreshTokenRepository,
    ITokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork
) : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand command,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var validateResult = validator.Validate(command);
        if (!validateResult.IsValid)
            return Result<LoginResponse>.Invalid(validateResult.Errors);

        var user = await userRepository.FindByEmailAsync(command.Email, cancellationToken);

        if (user is null)
            return Result<LoginResponse>.NotFound(new Error("USER_NOTFOUND", "User not found"));

        var provider = await userAuthProviderRepository.FindByUserIdAsync(user.Id, cancellationToken);
        var local = provider.FirstOrDefault(x => x.Provider == Provider.Local);

        if (local is null)
            return Result<LoginResponse>.NotFound(new Error("USER_NOTFOUND", "User not found"));

        var isPasswordValid = hasher.VerifyPassword(local.PasswordHash!, command.Password);                                             
        if (!isPasswordValid)
            return Result<LoginResponse>.NotFound(new Error("PASSWORD_INVALID", "Password invalid"));

        var dbRefreshToken = await refreshTokenRepository.FindByUserIdAsync(user.Id, cancellationToken);
        
        if (dbRefreshToken is not null && !dbRefreshToken.IsRevoked)
            dbRefreshToken.RevokeToken();

        var accessToken = tokenGenerator.GenerateAccessToken(user.Id, user.Email.Value, user.Role);
        var rawRefreshToken = tokenGenerator.GenerateRefreshToken();
        var newRefreshToken = RefreshToken.Create(user.Id, rawRefreshToken, DateTime.UtcNow.AddDays(7));

        await refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<LoginResponse>.Ok(new LoginResponse(user.Id, accessToken, rawRefreshToken));
    }
}
