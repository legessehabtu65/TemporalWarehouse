using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Infrastructure.Persistence;
using TemporalWarehouse.Infrastructure.Services;

namespace TemporalWarehouse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isTestingEnvironment = false)
    {
        // Database & infrastructure
        // In Testing environment, the WebApplicationFactory will override this
        if (!isTestingEnvironment)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                                  ?? "Host=localhost;Port=5432;Database=temporal_warehouse;Username=postgres;Password=admin";

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        // Register repositories and unit of work
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}

