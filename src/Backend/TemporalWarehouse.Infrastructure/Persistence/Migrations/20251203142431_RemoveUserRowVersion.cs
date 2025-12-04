using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemporalWarehouse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "users",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0],
                comment: "Updated by trigger on INSERT/UPDATE for optimistic concurrency");
        }
    }
}
