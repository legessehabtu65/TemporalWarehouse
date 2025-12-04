using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TemporalWarehouse.Infrastructure.Persistence;

/// <summary>
/// Factory for creating AppDbContext instances at design time.
/// Required by EF Core tools (migrations, etc.) when the DbContext needs to be created
/// without a running application host.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("TEMPORAL_WAREHOUSE_CONNECTION")
                               ?? "Host=localhost;Port=5432;Database=temporal_warehouse;Username=postgres;Password=admin";

        optionsBuilder.UseNpgsql(connectionString);
        return new AppDbContext(optionsBuilder.Options);
    }
}

