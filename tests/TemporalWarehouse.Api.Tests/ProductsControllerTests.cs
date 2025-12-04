using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TemporalWarehouse.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TemporalWarehouse.Api.Tests;

public class ProductsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ProductsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsPagedProducts()
    {
        // Arrange
        var product = await CreateProductAsync("Test Product", "TEST-001", 10.50m, 100);

        // Act
        var response = await _client.GetAsync("/api/products?pageNumber=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResponse<ProductResponse>>();
        result.Should().NotBeNull();
        result!.Items.Should().Contain(p => p.Id == product.Id);
        result.TotalCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetById_WhenProductExists_ReturnsProduct()
    {
        // Arrange
        var product = await CreateProductAsync("Test Product", "TEST-002", 15.75m, 50);

        // Act
        var response = await _client.GetAsync($"/api/products/{product.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ProductResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().Be(product.Id);
        result.Name.Should().Be("Test Product");
        result.Sku.Should().Be("TEST-002");
        result.Price.Should().Be(15.75m);
    }

    [Fact]
    public async Task GetById_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedProduct()
    {
        // Arrange
        var request = new CreateProductRequest("New Product", "NEW-001", 25.99m, 200);

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<ProductResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("New Product");
        result.Sku.Should().Be("NEW-001");
        result.Price.Should().Be(25.99m);
        result.CurrentQuantity.Should().Be(200);
    }

    [Fact]
    public async Task Create_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateProductRequest(string.Empty, "INV-001", -10m, -5);

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Update_WithValidData_UpdatesProduct()
    {
        // Arrange
        var product = await CreateProductAsync("Original Name", "ORIG-001", 10m, 50);
        var request = new UpdateProductRequest("Updated Name", "UPD-001", 20m);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/products/{product.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify update
        var getResponse = await _client.GetAsync($"/api/products/{product.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        updated!.Name.Should().Be("Updated Name");
        updated.Sku.Should().Be("UPD-001");
        updated.Price.Should().Be(20m);
    }

    [Fact]
    public async Task Update_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateProductRequest("Test", "TEST", 10m);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/products/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_WhenProductExists_DeletesProduct()
    {
        // Arrange
        var product = await CreateProductAsync("To Delete", "DEL-001", 10m, 10);

        // Act
        var response = await _client.DeleteAsync($"/api/products/{product.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify deletion
        var getResponse = await _client.GetAsync($"/api/products/{product.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Act
        var response = await _client.DeleteAsync($"/api/products/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddStock_WithValidQuantity_IncreasesStock()
    {
        // Arrange
        var product = await CreateProductAsync("Stock Test", "STK-001", 10m, 100);
        var request = new AdjustStockRequest(50, null);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/add", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify stock was increased by checking the product again
        var getResponse = await _client.GetAsync($"/api/products/{product.Id}");
        getResponse.EnsureSuccessStatusCode();
        var updatedProduct = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        updatedProduct!.CurrentQuantity.Should().Be(150);
    }

    [Fact]
    public async Task AddStock_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var request = new AdjustStockRequest(10, null);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/products/{Guid.NewGuid()}/stock/add", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RemoveStock_WithValidQuantity_DecreasesStock()
    {
        // Arrange
        var product = await CreateProductAsync("Remove Test", "REM-001", 10m, 100);
        var request = new AdjustStockRequest(30, null);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/remove", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify stock was decreased by checking the product again
        var getResponse = await _client.GetAsync($"/api/products/{product.Id}");
        getResponse.EnsureSuccessStatusCode();
        var updatedProduct = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        updatedProduct!.CurrentQuantity.Should().Be(70);
    }

    [Fact]
    public async Task RemoveStock_WhenQuantityWouldGoBelowZero_ReturnsConflict()
    {
        // Arrange
        var product = await CreateProductAsync("Conflict Test", "CON-001", 10m, 50);
        var request = new AdjustStockRequest(100, null); // More than available

        // Act
        var response = await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/remove", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetStockAsOf_WithValidTimestamp_ReturnsHistoricalQuantity()
    {
        // Arrange
        var product = await CreateProductAsync("History Test", "HIS-001", 10m, 0);

        var time1 = DateTimeOffset.UtcNow.AddHours(-2);
        var time2 = DateTimeOffset.UtcNow.AddHours(-1);
        var time3 = DateTimeOffset.UtcNow.AddMinutes(-30);

        // Add stock at time1
        await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/add",
            new AdjustStockRequest(10, time1));

        // Add stock at time2
        await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/add",
            new AdjustStockRequest(5, time2));

        // Remove stock at time3
        await _client.PostAsJsonAsync($"/api/products/{product.Id}/stock/remove",
            new AdjustStockRequest(3, time3));

        // Get stock as of time2 (should be 15: 10 + 5)
        var pastResponse = await _client.GetAsync(
            $"/api/products/{product.Id}/stock/as-of?at={Uri.EscapeDataString(time2.ToString("O"))}");
        pastResponse.EnsureSuccessStatusCode();
        var pastJson = await pastResponse.Content.ReadAsStringAsync();
        var pastDoc = JsonDocument.Parse(pastJson);
        pastDoc.RootElement.GetProperty("quantity").GetInt32().Should().Be(15);

        // Get current stock (should be 12: 10 + 5 - 3)
        var currentTime = DateTimeOffset.UtcNow;
        var currentResponse = await _client.GetAsync(
            $"/api/products/{product.Id}/stock/as-of?at={Uri.EscapeDataString(currentTime.ToString("O"))}");
        currentResponse.EnsureSuccessStatusCode();
        var currentJson = await currentResponse.Content.ReadAsStringAsync();
        var currentDoc = JsonDocument.Parse(currentJson);
        currentDoc.RootElement.GetProperty("quantity").GetInt32().Should().Be(12);
    }

    [Fact]
    public async Task GetStockAsOf_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}/stock/as-of");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<ProductResponse> CreateProductAsync(string name, string sku, decimal price, int initialQuantity)
    {
        var request = new CreateProductRequest(name, sku, price, initialQuantity);

        var response = await _client.PostAsJsonAsync("/api/products", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductResponse>())!;
    }
}

