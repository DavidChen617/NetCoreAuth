using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Application.Interfaces.IRepositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<RefreshToken?> FindByTokenAsync(string hashedToken, CancellationToken cancellationToken = default);
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    void Update(RefreshToken refreshToken);  
}
