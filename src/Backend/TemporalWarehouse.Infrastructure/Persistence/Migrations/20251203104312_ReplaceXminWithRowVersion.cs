using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemporalWarehouse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceXminWithRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "products");

            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "products",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);

            // Set initial row_version for existing rows
            migrationBuilder.Sql("UPDATE products SET row_version = decode(md5(random()::text), 'hex') WHERE row_version = '\\x'::bytea;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "products");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "products",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }
    }
}
