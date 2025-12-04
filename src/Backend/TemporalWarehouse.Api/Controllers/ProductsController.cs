using MediatR;
using Microsoft.AspNetCore.Mvc;
using TemporalWarehouse.Api.Contracts;
using TemporalWarehouse.Application.Products.Commands;
using TemporalWarehouse.Application.Products.Queries;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// TODO: Re-enable authorization when test authentication is properly configured
// [Microsoft.AspNetCore.Authorization.Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductResponse>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetProductsQuery(pageNumber, pageSize), cancellationToken);
        var response = new PagedResponse<ProductResponse>(
            result.Items.Select(MapToResponse).ToList(),
            result.TotalCount,
            result.PageNumber,
            result.PageSize,
            result.TotalPages);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);
        if (product is null)
            return NotFound();

        return Ok(MapToResponse(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(request.Name, request.Sku, request.Price, request.InitialQuantity);
        var product = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, MapToResponse(product));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(id, request.Name, request.Sku, request.Price);
        var updated = await _mediator.Send(command, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteProductCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/stock/add")]
    public async Task<ActionResult> AddStock(Guid id, [FromBody] AdjustStockRequest request, CancellationToken cancellationToken)
    {
        var cmd = new AddStockCommand(id, request.Quantity, request.OccurredAt ?? DateTimeOffset.UtcNow);

        try
        {
            var adjustment = await _mediator.Send(cmd, cancellationToken);
            return Ok(new
            {
                adjustment.Id,
                adjustment.ProductId,
                adjustment.Type,
                adjustment.QuantityChanged,
                adjustment.NewTotal,
                adjustment.OccurredAt
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/stock/remove")]
    public async Task<ActionResult> RemoveStock(Guid id, [FromBody] AdjustStockRequest request, CancellationToken cancellationToken)
    {
        var cmd = new RemoveStockCommand(id, request.Quantity, request.OccurredAt ?? DateTimeOffset.UtcNow);

        try
        {
            var adjustment = await _mediator.Send(cmd, cancellationToken);
            return Ok(new
            {
                adjustment.Id,
                adjustment.ProductId,
                adjustment.Type,
                adjustment.QuantityChanged,
                adjustment.NewTotal,
                adjustment.OccurredAt
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}/stock/as-of")]
    public async Task<ActionResult> GetStockAsOf(Guid id, [FromQuery] DateTimeOffset at, CancellationToken cancellationToken)
    {
        var quantity = await _mediator.Send(new GetStockAsOfQuery(id, at), cancellationToken);

        if (quantity is null)
            return NotFound();

        return Ok(new { ProductId = id, AsOf = at, Quantity = quantity.Value });
    }

    private static ProductResponse MapToResponse(Product product)
        => new(product.Id, product.Name, product.Sku, product.Price, product.CurrentQuantity);
}


