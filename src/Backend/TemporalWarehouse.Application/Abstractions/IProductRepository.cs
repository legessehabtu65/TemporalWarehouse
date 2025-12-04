using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int?> GetQuantityAsOfAsync(Guid id, DateTimeOffset timestamp, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task RemoveAsync(Product product, CancellationToken cancellationToken = default);
    Task AddStockAdjustmentAsync(StockAdjustment adjustment, CancellationToken cancellationToken = default);
    Task MarkProductQuantityAsModifiedAsync(Product product, CancellationToken cancellationToken = default);
}


