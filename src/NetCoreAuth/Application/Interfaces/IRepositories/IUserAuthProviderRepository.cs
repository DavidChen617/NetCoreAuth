using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Application.Interfaces.IRepositories;

public interface IUserAuthProviderRepository
{
    Task<List<UserAuthProvider>> FindByUserIdAsync(Guid userId,  CancellationToken cancellationToken = default);
    Task<UserAuthProvider?> FindByProviderAsync(Provider provider, string providerUserId,  CancellationToken cancellationToken = default);                                                     
    Task AddAsync(UserAuthProvider userAuthProvider, CancellationToken cancellationToken = default);
    void Update(UserAuthProvider userAuthProvider); 
}
