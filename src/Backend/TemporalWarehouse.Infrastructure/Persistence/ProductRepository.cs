using Microsoft.EntityFrameworkCore;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .Include(p => p.Adjustments)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken)
;
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products.AsNoTracking().OrderBy(p => p.Name);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken)
;

        return (items, totalCount);
    }

    public async Task<int?> GetQuantityAsOfAsync(Guid id, DateTimeOffset timestamp, CancellationToken cancellationToken = default)
    {
        var productExists = await _dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.Id == id, cancellationToken)
;

        if (!productExists)
            return null;

        var sum = await _dbContext.StockAdjustments
            .AsNoTracking()
            .Where(a => a.ProductId == id && a.OccurredAt <= timestamp)
            .OrderBy(a => a.OccurredAt)
            .Select(a => a.Type == StockAdjustmentType.Add ? a.QuantityChanged : -a.QuantityChanged)
            .SumAsync(cancellationToken)
;

        return sum;
    }

    public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.Sku == sku, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
    }

    public Task RemoveAsync(Product product, CancellationToken cancellationToken = default)
    {
        _dbContext.Products.Remove(product);
        return Task.CompletedTask;
    }

    public async Task AddStockAdjustmentAsync(StockAdjustment adjustment, CancellationToken cancellationToken = default)
    {
        await _dbContext.StockAdjustments.AddAsync(adjustment, cancellationToken);
    }

    public Task MarkProductQuantityAsModifiedAsync(Product product, CancellationToken cancellationToken = default)
    {
        // Explicitly mark CurrentQuantity as modified
        // This ensures EF Core includes it in the UPDATE statement with RowVersion check
        // The UPDATE will be: UPDATE products SET current_quantity = @value WHERE id = @id AND row_version = @oldRowVersion
        // If another transaction modified the product, the RowVersion won't match and we'll get DbUpdateConcurrencyException
        var entry = _dbContext.Entry(product);
        
        // Ensure the entity is tracked
        if (entry.State == EntityState.Detached)
        {
            _dbContext.Products.Attach(product);
            entry = _dbContext.Entry(product);
        }
        
        // Mark CurrentQuantity as modified explicitly
        // This ensures it's included in the UPDATE statement
        entry.Property(p => p.CurrentQuantity).IsModified = true;
        
        // Ensure the entity is marked as modified (not just the property)
        // This guarantees EF Core will generate an UPDATE statement
        if (entry.State == EntityState.Unchanged)
        {
            entry.State = EntityState.Modified;
        }
        
        return Task.CompletedTask;
    }
}


