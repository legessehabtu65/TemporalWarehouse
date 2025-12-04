using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Infrastructure.Persistence;

namespace TemporalWarehouse.Api.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private static readonly string TestDatabaseName = $"TestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureServices(services =>
        {
            // Remove any existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Use in-memory database for testing
            // Note: Concurrency checking with RowVersion is skipped for in-memory database
            // See README.md for details on concurrency testing limitations
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(TestDatabaseName);
                options.EnableSensitiveDataLogging();
            });
        });
    }
}
