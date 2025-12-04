namespace TemporalWarehouse.Domain.Products;

public enum StockAdjustmentType
{
    Add = 1,
    Remove = 2
}

/// <summary>
/// Immutable log entry for every stock change of a product.
/// </summary>
public class StockAdjustment
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public StockAdjustmentType Type { get; private set; }

    /// <summary>
    /// The absolute quantity that was changed (always positive).
    /// </summary>
    public int QuantityChanged { get; private set; }

    /// <summary>
    /// The resulting total quantity after this adjustment.
    /// </summary>
    public int NewTotal { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    private StockAdjustment()
    {
    }

    public StockAdjustment(
        Guid id,
        Guid productId,
        StockAdjustmentType type,
        int quantityChanged,
        int newTotal,
        DateTimeOffset occurredAt)
    {
        if (quantityChanged <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantityChanged), "Quantity must be positive.");

        Id = id;
        ProductId = productId;
        Type = type;
        QuantityChanged = quantityChanged;
        NewTotal = newTotal;
        OccurredAt = occurredAt;
    }
}


