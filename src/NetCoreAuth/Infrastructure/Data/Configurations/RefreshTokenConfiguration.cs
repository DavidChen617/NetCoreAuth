using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Infrastructure.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Token);

        builder.Property(x => x.ExpiresAt)
            .HasComment("Token expiration time. Tokens past this time are considered invalid.");

        builder.Property(x => x.IsRevoked)
            .HasComment("Indicates whether the token has been revoked. Set to true on logout or token rotation.");

        builder.Property(x => x.CreatedAt);
    }
}
