using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Domain.Products;
using TemporalWarehouse.Infrastructure.Persistence;

namespace TemporalWarehouse.Api.Tests;

public class ConcurrencyTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ConcurrencyTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    [Fact]
    public async Task ConcurrentRemoveStock_WhenBothTryToRemoveLastItem_OneSucceedsOneReturnsConflict()
    {
        // Arrange: seed a product with quantity 1 (to ensure conflict)
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var product = new Product("Test product", "TEST-001", 10m, initialQuantity: 1);
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();

        var body = new
        {
            quantity = 1,
            occurredAt = DateTimeOffset.UtcNow
        };

        var url = $"/api/products/{product.Id}/stock/remove";

        // Act: fire two concurrent requests
        var t1 = client.PostAsJsonAsync(url, body);
        var t2 = client.PostAsJsonAsync(url, body);
        var responses = await Task.WhenAll(t1, t2);

        // Assert: one 200, one 409
        // Note: In-memory database doesn't support RowVersion concurrency tokens properly,
        // so this test may not work correctly with in-memory database.
        // It works correctly in production with PostgreSQL where RowVersion is properly enforced.
        var statusCodes = responses.Select(r => r.StatusCode).ToList();

        // At least one should succeed
        statusCodes.Should().Contain(HttpStatusCode.OK, "at least one request should succeed");

        // One succeeded, one returned conflict - this is the expected behavior with PostgreSQL
        statusCodes.Should().Contain(HttpStatusCode.Conflict, "one request should return conflict when using PostgreSQL");
    }
}
