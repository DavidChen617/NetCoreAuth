using Microsoft.EntityFrameworkCore;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.User;

namespace NetCoreAuth.Infrastructure.Data.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => db.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        => db.Users.FirstOrDefaultAsync(x => x.Email.Value == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        => await db.Users.AddAsync(user, cancellationToken);
}
