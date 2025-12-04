namespace TemporalWarehouse.Api.Contracts;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int CurrentQuantity);

public sealed record CreateProductRequest(
    string Name,
    string Sku,
    decimal Price,
    int InitialQuantity);

public sealed record UpdateProductRequest(
    string Name,
    string Sku,
    decimal Price);

public sealed record AdjustStockRequest(
    int Quantity,
    DateTimeOffset? OccurredAt);

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);


