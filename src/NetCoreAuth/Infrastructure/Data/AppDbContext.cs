using Microsoft.EntityFrameworkCore;
using NetCoreAuth.Domain.Aggregates.Auth;
using NetCoreAuth.Domain.Aggregates.User;

namespace NetCoreAuth.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
    public virtual DbSet<User>  Users { get; set; }
    public virtual DbSet<UserAuthProvider>  UserAuthProviders { get; set; }
    public virtual DbSet<RefreshToken>  RefreshTokens { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)                                                                             
    {                                                                                                                                              
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);                                                             
    }
}
