using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Products.Commands;

public sealed record RemoveStockCommand(Guid ProductId, int Quantity, DateTimeOffset OccurredAt) : IRequest<StockAdjustment>;

public sealed class RemoveStockCommandHandler : IRequestHandler<RemoveStockCommand, StockAdjustment>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveStockCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockAdjustment> Handle(RemoveStockCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken)
                      ?? throw new KeyNotFoundException($"Product {command.ProductId} not found.");

        // Domain method validates: cannot go below zero
        var adjustment = product.RemoveStock(command.Quantity, command.OccurredAt);

        await _repository.MarkProductQuantityAsModifiedAsync(product, cancellationToken);
        await _repository.AddStockAdjustmentAsync(adjustment, cancellationToken);

        // If concurrency conflict happens here => DbUpdateConcurrencyException => Global middleware => 409
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return adjustment;
    }
}


