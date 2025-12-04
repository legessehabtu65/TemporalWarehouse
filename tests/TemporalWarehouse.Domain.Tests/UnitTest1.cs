using FluentAssertions;
using TemporalWarehouse.Domain.Products;

namespace TemporalWarehouse.Domain.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidArgs_SetsProperties()
    {
        var product = new Product("Widget", "W-123", 12.34m, 5);

        product.Name.Should().Be("Widget");
        product.Sku.Should().Be("W-123");
        product.Price.Should().Be(12.34m);
        product.CurrentQuantity.Should().Be(5);
        product.Adjustments.Should().HaveCount(1);
    }

    [Fact]
    public void AddStock_IncreasesQuantityAndTracksAdjustment()
    {
        var product = new Product("Widget", "W-123", 12.34m, 0);
        var now = DateTimeOffset.UtcNow;

        var adjustment = product.AddStock(3, now);

        product.CurrentQuantity.Should().Be(3);
        adjustment.NewTotal.Should().Be(3);
        product.Adjustments.Should().Contain(adjustment);
    }

    [Fact]
    public void RemoveStock_WhenInsufficient_Throws()
    {
        var product = new Product("Widget", "W-123", 12.34m, 1);

        Action act = () => product.RemoveStock(5, DateTimeOffset.UtcNow);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Stock quantity cannot drop below zero.");
    }
}
