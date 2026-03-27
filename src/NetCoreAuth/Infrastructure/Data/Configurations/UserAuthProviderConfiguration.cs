using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCoreAuth.Domain.Aggregates.Auth;

namespace NetCoreAuth.Infrastructure.Data.Configurations;

public class UserAuthProviderConfiguration : IEntityTypeConfiguration<UserAuthProvider>
{
    public void Configure(EntityTypeBuilder<UserAuthProvider> builder)
    {
        builder.ToTable("UserAuthProviders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Provider)
            .HasComment("User provider name, e.g. local, google")
            .HasConversion<string>();

        builder.Property(x => x.UserId)
            .HasComment("Unique identifier");

        builder.Property(x => x.PasswordHash)
            .HasComment("A hashed password");

        builder.Property(x => x.ProviderUserId)
            .HasComment("User ID of external login provider, such as Google sub, Line userId, null for local login");

        builder.Property(x => x.CreatedAt);
        builder.Property(x => x.UpdatedAt);
    }
}
