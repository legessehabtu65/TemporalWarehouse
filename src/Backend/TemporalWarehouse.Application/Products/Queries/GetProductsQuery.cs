using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Application.Common.Models;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Products.Queries;

public sealed record GetProductsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PagedResult<Product>>;

public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<Product>>
{
    private readonly IProductRepository _repository;

    public GetProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<Product>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _repository.GetPageAsync(request.PageNumber, request.PageSize, cancellationToken);
        return new PagedResult<Product>(items, total, request.PageNumber, request.PageSize);
    }
}


