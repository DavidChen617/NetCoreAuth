using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCoreAuth.Domain.Aggregates.User;

namespace NetCoreAuth.Infrastructure.Data.Configurations;

public class UserConfiguration: IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        
        builder.ComplexProperty(u => u.Email, email =>
        {
            email.Property(x =>x.Value)
                .HasColumnName("Email")
                .HasMaxLength(256)
                .IsRequired()
                .HasComment("Email address");;
        });
        
        builder.Property(u => u.Name)
            .HasMaxLength(128)
            .HasComment("User name");
        
        builder.Property(u => u.Role)                                                                                                   
            .HasConversion<string>()                                                                                                    
            .HasComment("User role: User, Admin");

        builder.Property(x => x.CreatedAt);
        builder.Property(x => x.UpdatedAt);
    }
}
