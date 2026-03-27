using Microsoft.EntityFrameworkCore;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Infrastructure.Data.Repositories;

public class UserAuthProviderRepository(AppDbContext db) : IUserAuthProviderRepository
{
    public async Task<List<UserAuthProvider>> FindByUserIdAsync(Guid userId,
        CancellationToken cancellationToken = default)
        => await db.UserAuthProviders.Where(u => u.UserId == userId).ToListAsync(cancellationToken);

    public async Task<UserAuthProvider?> FindByProviderAsync(Provider provider, string providerUserId,
        CancellationToken cancellationToken = default)
        => await db.UserAuthProviders.FirstOrDefaultAsync(                                                                          
            p => p.Provider == provider && p.ProviderUserId == providerUserId, cancellationToken);

    public async Task AddAsync(UserAuthProvider userAuthProvider, CancellationToken cancellationToken = default)
        => await db.UserAuthProviders.AddAsync(userAuthProvider, cancellationToken);

    public void Update(UserAuthProvider userAuthProvider)
        => db.UserAuthProviders.Update(userAuthProvider);
}
