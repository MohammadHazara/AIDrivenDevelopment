using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Infrastructure.Configuration;
using Collectia.AIDD.Infrastructure.Persistence;
using Collectia.AIDD.Infrastructure.Persistence.Repositories;
using Collectia.AIDD.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Collectia.AIDD.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // Services
        services.AddScoped<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpContextAccessor();

        // JWT Settings
        var jwtSection = configuration.GetSection("JwtSettings");
        var jwtSettings = new JwtSettings
        {
            SecretKey = jwtSection["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is missing"),
            Issuer = jwtSection["Issuer"] ?? "Collectia.AIDD.Api",
            Audience = jwtSection["Audience"] ?? "Collectia.AIDD.Client",
            AccessTokenExpirationMinutes = int.Parse(jwtSection["AccessTokenExpirationMinutes"] ?? "15"),
            RefreshTokenExpirationDays = int.Parse(jwtSection["RefreshTokenExpirationDays"] ?? "7")
        };
        services.AddSingleton(jwtSettings);

        return services;
    }
}
