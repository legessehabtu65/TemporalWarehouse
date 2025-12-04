using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemporalWarehouse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentQuantityTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create a function to update current_quantity when stock adjustments are inserted
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION update_product_current_quantity()
                RETURNS TRIGGER AS $$
                BEGIN
                    UPDATE products 
                    SET current_quantity = NEW.new_total
                    WHERE id = NEW.product_id;
                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;
            ");

            // Create trigger to automatically update current_quantity when stock adjustments are inserted
            migrationBuilder.Sql(@"
                CREATE TRIGGER update_product_current_quantity
                AFTER INSERT ON stock_adjustments
                FOR EACH ROW
                EXECUTE FUNCTION update_product_current_quantity();
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop trigger and function
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS update_product_current_quantity ON stock_adjustments;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS update_product_current_quantity();");
        }
    }
}
