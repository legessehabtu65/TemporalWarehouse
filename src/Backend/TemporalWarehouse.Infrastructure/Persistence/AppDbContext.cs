using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using TemporalWarehouse.Domain.Products;
using TemporalWarehouse.Domain.Users;

namespace TemporalWarehouse.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(builder =>
        {
            builder.ToTable("products");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("id");

            builder.Property(p => p.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Sku)
                .HasColumnName("sku")
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(p => p.Sku)
                .IsUnique();

            builder.Property(p => p.Price)
                .HasColumnName("price")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            builder.Property(p => p.CurrentQuantity)
                .HasColumnName("current_quantity")
                .IsRequired();

            builder.HasMany(p => p.Adjustments)
                .WithOne()
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(p => p.Adjustments)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Configure RowVersion as concurrency token for PostgreSQL
            // For in-memory database (tests), RowVersion is ignored via conditional configuration
            // The provider check happens at runtime, so we need to handle both cases
            
            // Default: Configure RowVersion for PostgreSQL (production)
            // This will be used when running with PostgreSQL provider
            builder.Property(p => p.RowVersion)
                .HasColumnName("row_version")
                .HasColumnType("bytea")
                .IsRequired()
                .ValueGeneratedOnAddOrUpdate()
                .IsConcurrencyToken()
                .HasComment("Updated by trigger on INSERT/UPDATE for optimistic concurrency");
            
            // Note: For in-memory database tests, the WebApplicationFactory overrides the DbContext
            // configuration, so RowVersion will be ignored in that context
        });

        modelBuilder.Entity<StockAdjustment>(builder =>
        {
            builder.ToTable("stock_adjustments");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .HasColumnName("id");

            builder.Property(a => a.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            builder.Property(a => a.Type)
                .HasColumnName("type")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(a => a.QuantityChanged)
                .HasColumnName("quantity_changed")
                .IsRequired();

            builder.Property(a => a.NewTotal)
                .HasColumnName("new_total")
                .IsRequired();

            builder.Property(a => a.OccurredAt)
                .HasColumnName("occurred_at")
                .IsRequired();

            builder.HasIndex(a => new { a.ProductId, a.OccurredAt });
        });

        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("users");
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasColumnName("id");

            builder.Property(u => u.Email)
                .HasColumnName("email")
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.Property(u => u.Username)
                .HasColumnName("username")
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(u => u.Username)
                .IsUnique();

            builder.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(u => u.FirstName)
                .HasColumnName("first_name")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .HasColumnName("last_name")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .HasColumnName("updated_at");
        });
    }
}
