using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Application.Common.Exceptions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Products.Commands;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal Price,
    int InitialQuantity) : IRequest<Product>;

public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Product>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Product> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // Check if SKU already exists
        if (await _repository.ExistsBySkuAsync(command.Sku, cancellationToken))
        {
            throw new DuplicateKeyException(
                "A product with this SKU already exists. Please use a different SKU.",
                "IX_products_sku",
                "products");
        }

        var product = new Product(command.Name, command.Sku, command.Price, command.InitialQuantity);
        await _repository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        // EF Core's RETURNING clause should automatically update the RowVersion property
        // The PostgreSQL trigger sets it, and RETURNING reads it back into the tracked entity
        return product;
    }
}
