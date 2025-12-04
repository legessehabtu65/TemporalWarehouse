using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Products.Queries;

public sealed record GetProductByIdQuery(Guid ProductId) : IRequest<Product?>;

public sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetByIdAsync(request.ProductId, cancellationToken);
    }
}


