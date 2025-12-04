namespace TemporalWarehouse.Domain.Products;

/// <summary>
/// Aggregate root representing a stock keeping unit in the warehouse.
/// Quantity can only be changed through stock adjustments.
/// </summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    /// <summary>
    /// Current on-hand quantity, derived from stock adjustments.
    /// </summary>
    public int CurrentQuantity { get; private set; }

    /// <summary>
    /// Row version for optimistic concurrency control.
    /// Automatically updated by EF Core on save.
    /// </summary>
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private readonly List<StockAdjustment> _adjustments = new();
    public IReadOnlyCollection<StockAdjustment> Adjustments => _adjustments.AsReadOnly();

    private Product()
    {
    }

    public Product(string name, string sku, decimal price, int initialQuantity = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required", nameof(sku));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        if (initialQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialQuantity), "Initial quantity cannot be negative.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Sku = sku.Trim();
        Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero);
        CurrentQuantity = 0;

        if (initialQuantity > 0)
            ApplyAdjustment(StockAdjustmentType.Add, initialQuantity, DateTimeOffset.UtcNow);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        Name = name.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }

    public StockAdjustment AddStock(int quantity, DateTimeOffset occurredAt)
        => ApplyAdjustment(StockAdjustmentType.Add, quantity, occurredAt);

    public StockAdjustment RemoveStock(int quantity, DateTimeOffset occurredAt)
        => ApplyAdjustment(StockAdjustmentType.Remove, quantity, occurredAt);

    private StockAdjustment ApplyAdjustment(StockAdjustmentType type, int quantity, DateTimeOffset occurredAt)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        var delta = type == StockAdjustmentType.Add ? quantity : -quantity;
        var newTotal = CurrentQuantity + delta;
        if (newTotal < 0)
            throw new InvalidOperationException("Stock quantity cannot drop below zero.");

        var adjustment = new StockAdjustment(
            Guid.NewGuid(),
            Id,
            type,
            quantity,
            newTotal,
            occurredAt);

        _adjustments.Add(adjustment);
        CurrentQuantity = newTotal;

        return adjustment;
    }
}


