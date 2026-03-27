using NetCoreAuth.Application.Interfaces.IRepositories;

namespace NetCoreAuth.Infrastructure.Data.Repositories;

public class EfUnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => db.SaveChangesAsync(cancellationToken);
}
