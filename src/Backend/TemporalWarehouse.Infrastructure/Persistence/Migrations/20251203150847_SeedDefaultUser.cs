using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemporalWarehouse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Note: User seeding is handled by DataSeeder service on application startup
            // This migration is kept for migration history consistency
            // See: Infrastructure/Persistence/DataSeeder.cs
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // DataSeeder handles cleanup, but we can add SQL here if needed
        }
    }
}
