using Microsoft.EntityFrameworkCore;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Infrastructure.Data.Repositories;

public class RefreshTokenRepository(AppDbContext db): IRefreshTokenRepository
{
    public async Task<RefreshToken?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await db.RefreshTokens.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }

    public async Task<RefreshToken?> FindByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await db.RefreshTokens.FirstOrDefaultAsync(
            x => x.Token == token && !x.IsRevoked, cancellationToken);
    }

    public async Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await db.RefreshTokens.AddAsync(refreshToken,  cancellationToken);
    }

    public void Update(RefreshToken refreshToken)
    {
        db.RefreshTokens.Update(refreshToken);
    }
}
