using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemporalWarehouse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRowVersionTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte[]>(
                name: "row_version",
                table: "products",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                comment: "Updated by trigger on INSERT/UPDATE for optimistic concurrency",
                oldClrType: typeof(byte[]),
                oldType: "bytea",
                oldRowVersion: true);

            // Create a function to update row_version on INSERT and UPDATE
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION update_row_version()
                RETURNS TRIGGER AS $$
                BEGIN
                    NEW.row_version = decode(md5(random()::text || clock_timestamp()::text), 'hex');
                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;
            ");

            // Create trigger to automatically update row_version on INSERT and UPDATE
            migrationBuilder.Sql(@"
                CREATE TRIGGER update_products_row_version
                BEFORE INSERT OR UPDATE ON products
                FOR EACH ROW
                EXECUTE FUNCTION update_row_version();
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop trigger and function
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS update_products_row_version ON products;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS update_row_version();");

            migrationBuilder.AlterColumn<byte[]>(
                name: "row_version",
                table: "products",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "bytea",
                oldRowVersion: true,
                oldComment: "Updated by trigger on INSERT/UPDATE for optimistic concurrency");
        }
    }
}
