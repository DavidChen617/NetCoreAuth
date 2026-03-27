using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NetCoreAuth.Application.Interfaces;
using NetCoreAuth.Application.Interfaces.IRepositories;
using NetCoreAuth.Domain.Aggregates.User;
using NetCoreAuth.Infrastructure.Auth;
using NetCoreAuth.Infrastructure.Data;
using NetCoreAuth.Infrastructure.Data.Repositories;
using NetCoreAuth.Infrastructure.Options;

namespace NetCoreAuth.Infrastructure;

public static class Dependency
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructureService(IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlite("Data Source=app.db")
                    .EnableSensitiveDataLogging()
                    .LogTo(Console.WriteLine, LogLevel.Information);
            });
            
            services.Configure<JwtOption>(configuration.GetSection(nameof(JwtOption)));
            
            // jwt
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(option =>
                {
                    option.TokenValidationParameters = new()
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["JwtOption:Issuer"],
                        ValidAudience = configuration["JwtOption:Audience"],
                        IssuerSigningKey =
                            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtOption:SecretKey"]!))
                    };
                });

            services.AddAuthorization();

            services.AddScoped<IUnitOfWork, EfUnitOfWork>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUserAuthProviderRepository, UserAuthProviderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();                                                                                 
            services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
            return services;
        }
    }
}
