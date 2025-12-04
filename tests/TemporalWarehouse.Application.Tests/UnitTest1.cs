using FluentAssertions;
using Moq;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Application.Products.Commands;
using TemporalWarehouse.Application.Products.Queries;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Application.Tests;

public class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesProductAndSaves()
    {
        var repoMock = new Mock<IProductRepository>();
        var uowMock = new Mock<IUnitOfWork>();
        var handler = new CreateProductCommandHandler(repoMock.Object, uowMock.Object);

        var command = new CreateProductCommand("Widget", "W-1", 10m, 2);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Widget");
        result.Sku.Should().Be("W-1");
        result.Price.Should().Be(10m);
        result.CurrentQuantity.Should().Be(2);

        repoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

public class AddStockCommandHandlerTests
{
    [Fact]
    public async Task Handle_AddsStock_WhenProductExists()
    {
        var product = new Product("Widget", "W-1", 10m, 1);
        var repoMock = new Mock<IProductRepository>();
        repoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        var uowMock = new Mock<IUnitOfWork>();
        var handler = new AddStockCommandHandler(repoMock.Object, uowMock.Object);

        var cmd = new AddStockCommand(product.Id, 2, DateTimeOffset.UtcNow);

        var adj = await handler.Handle(cmd, CancellationToken.None);

        product.CurrentQuantity.Should().Be(3);
        adj.NewTotal.Should().Be(3);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Throws_WhenProductMissing()
    {
        var repoMock = new Mock<IProductRepository>();
        repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);
        var uowMock = new Mock<IUnitOfWork>();
        var handler = new AddStockCommandHandler(repoMock.Object, uowMock.Object);

        var cmd = new AddStockCommand(Guid.NewGuid(), 1, DateTimeOffset.UtcNow);

        Func<Task> act = async () => await handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

public class GetProductsQueryHandlerTests
{
    [Fact]
    public async Task Handle_UsesPaginationFromRepository()
    {
        var repoMock = new Mock<IProductRepository>();
        var products = new List<Product> { new("A", "A1", 1m, 0), new("B", "B1", 2m, 0) };
        repoMock.Setup(r => r.GetPageAsync(2, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Product>)products.Take(1).ToList(), 2));

        var handler = new GetProductsQueryHandler(repoMock.Object);
        var query = new GetProductsQuery(PageNumber: 2, PageSize: 1);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(1);
    }
}
