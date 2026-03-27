using CoreMesh.Dispatching.Abstractions;
using CoreMesh.Result;
using CoreMesh.Result.Extensions;
using CoreMesh.Validation.Abstractions;
using CoreMesh.Validation.Abstractions.Extensions;
using NetCoreAuth.Application.Interfaces;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.Auth;
using NetCoreAuth.Domain.Aggregates.User;

namespace NetCoreAuth.Application.UseCase.Auth;

public record RegisterCommand(string Email, string Name, string Password)
    : IRequest<Result<RegisterResponse>>, IValidatable<RegisterCommand>
{
    public void ConfigureValidateRules(IValidationBuilder<RegisterCommand> builder)
    {
        builder.For(x => x.Email)
            .NotEmpty()
            .MaxLength(256, "The email length cannot be greater than 256!")
            .NotNull();

        builder.For(x => x.Password)
            .NotEmpty("Password can not be empty!")
            .NotNull("Password can not be empty!");
    }
}

public record RegisterResponse(Guid UserId);

public class RegisterHandler(
    IValidator validator,
    IUserRepository userRepository,
    IUserAuthProviderRepository userAuthProviderRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher) : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    public async Task<Result<RegisterResponse>> Handle(RegisterCommand command,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var validateResult = validator.Validate(command);
        if (!validateResult.IsValid)
            return Result<RegisterResponse>.Invalid(validateResult.Errors);

        var existed = await userRepository.FindByEmailAsync(command.Email, cancellationToken);

        if (existed is not null)
            return Result<RegisterResponse>.BadRequest(new Error("User Existed", "user already exists"));

        var user = User.Create(command.Email, command.Name);
        var passwordHash = passwordHasher.HashPassword(command.Password);
        var userAuthProvider = UserAuthProvider.Create(user.Id, Provider.Local, passwordHash: passwordHash);
        await userRepository.AddAsync(user, cancellationToken);
        await userAuthProviderRepository.AddAsync(userAuthProvider, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<RegisterResponse>.Created(new RegisterResponse(user.Id));
    }
}
