using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace TemporalWarehouse.Api.Tests;

public class TestWebApplicationFactoryBak : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres;

    public TestWebApplicationFactoryBak()
    {
        _postgres = new PostgreSqlBuilder()
            .WithDatabase("temporalwarehouse_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithImage("postgres:16-alpine")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgres.StopAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove default AppDbContext registrations (InMemory)
            var descriptors = services
                .Where(s => s.ServiceType == typeof(DbContextOptions<AppDbContext>))
                .ToList();

            foreach (var d in descriptors)
                services.Remove(d);

            // Register real PostgreSQL-backed AppDbContext for tests
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(_postgres.GetConnectionString());
            });

            // Apply migrations automatically
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        });
    }
}
