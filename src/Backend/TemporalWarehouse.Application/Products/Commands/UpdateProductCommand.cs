using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Application.Common.Exceptions;

namespace TemporalWarehouse.Application.Products.Commands;

public sealed record UpdateProductCommand(
    Guid ProductId,
    string Name,
    string Sku,
    decimal Price) : IRequest<bool>;

public sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product is null)
            return false;

        // Check if SKU is being changed and if the new SKU already exists
        if (!string.Equals(product.Sku, command.Sku, StringComparison.OrdinalIgnoreCase))
        {
            if (await _repository.ExistsBySkuAsync(command.Sku, cancellationToken))
            {
                throw new DuplicateKeyException(
                    "A product with this SKU already exists. Please use a different SKU.",
                    "IX_products_sku",
                    "products");
            }

            typeof(Domain.Products.Product).GetProperty(nameof(Domain.Products.Product.Sku))!
                .SetValue(product, command.Sku);
        }

        product.Rename(command.Name);
        product.ChangePrice(command.Price);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}


