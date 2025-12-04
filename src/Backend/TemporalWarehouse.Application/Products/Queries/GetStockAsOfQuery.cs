using MediatR;
using TemporalWarehouse.Application.Abstractions;

namespace TemporalWarehouse.Application.Products.Queries;

public sealed record GetStockAsOfQuery(Guid ProductId, DateTimeOffset AsOf) : IRequest<int?>;

public sealed class GetStockAsOfQueryHandler : IRequestHandler<GetStockAsOfQuery, int?>
{
    private readonly IProductRepository _repository;

    public GetStockAsOfQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<int?> Handle(GetStockAsOfQuery query, CancellationToken cancellationToken)
    {
        return _repository.GetQuantityAsOfAsync(query.ProductId, query.AsOf, cancellationToken);
    }
}


