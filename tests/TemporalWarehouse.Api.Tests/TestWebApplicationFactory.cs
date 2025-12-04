using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Infrastructure.Persistence;

namespace TemporalWarehouse.Api.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration (InMemory)
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // 👉 Use YOUR local PostgreSQL here
            var connectionString = "Host=localhost;Port=5432;Database=temporalwarehouse_test;Username=postgres;Password=admin";

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            // Apply migrations automatically
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        });
    }

    public void ResetDatabase()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Disable FK checks temporarily
        db.Database.ExecuteSqlRaw("SET session_replication_role = 'replica';");

        // Truncate all domain tables
        db.Database.ExecuteSqlRaw(@"
            TRUNCATE TABLE 
                products,
                stock_adjustments
            RESTART IDENTITY CASCADE;
        ");

        // Re-enable FK checks
        db.Database.ExecuteSqlRaw("SET session_replication_role = 'origin';");
    }

}
