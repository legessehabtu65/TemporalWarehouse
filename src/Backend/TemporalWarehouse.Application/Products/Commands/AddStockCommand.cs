using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Products.Commands;

public sealed record AddStockCommand(Guid ProductId, int Quantity, DateTimeOffset OccurredAt) : IRequest<StockAdjustment>;

public sealed class AddStockCommandHandler : IRequestHandler<AddStockCommand, StockAdjustment>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddStockCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockAdjustment> Handle(AddStockCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Product {command.ProductId} not found.");

        // Domain logic: updates CurrentQuantity + creates adjustment
        var adjustment = product.AddStock(command.Quantity, command.OccurredAt);

        // Mark quantity as modified + add adjustment
        await _repository.MarkProductQuantityAsModifiedAsync(product, cancellationToken);
        await _repository.AddStockAdjustmentAsync(adjustment, cancellationToken);

        // 🔴 If another request already updated this row_version,
        // this SaveChangesAsync will throw DbUpdateConcurrencyException
        // which your middleware will turn into HTTP 409
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return adjustment;
    }
}


