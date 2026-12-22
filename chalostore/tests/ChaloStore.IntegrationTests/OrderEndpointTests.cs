using System.Net.Http.Json;
using ChaloStore.Orders;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ChaloStore.IntegrationTests;

public sealed class OrderEndpointTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        await SeedDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreateOrder_ShouldDecreaseStockAndPersistOrder()
    {
        var order = new Order { ProductId = 1, CustomerEmail = "customer@test.com" };

        using var response = await _client.PostAsJsonAsync("/orders", order);

        response.EnsureSuccessStatusCode();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ChaloStoreDbContext>();
        var product = await db.Products.FindAsync(1);
        var storedOrder = await db.Orders.FirstOrDefaultAsync(o => o.CustomerEmail == "customer@test.com");

        product!.Stock.Should().Be(99);
        storedOrder.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateOrder_LastUnit_ShouldRejectSecondOrder()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ChaloStoreDbContext>();
            var product = await db.Products.FindAsync(1);
            product!.Stock = 1;
            await db.SaveChangesAsync();
        }

        var order = new Order { ProductId = 1, CustomerEmail = "last@example.com" };
        using var first = await _client.PostAsJsonAsync("/orders", order);
        using var second = await _client.PostAsJsonAsync("/orders", order);

        first.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        second.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        (await second.Content.ReadAsStringAsync()).Should().Be("Product not available");
        using var check = _factory.Services.CreateScope();
        var stored = check.ServiceProvider.GetRequiredService<ChaloStoreDbContext>();
        (await stored.Products.SingleAsync(p => p.Id == 1)).Stock.Should().Be(0);
        (await stored.Orders.SingleAsync()).CustomerEmail.Should().Be(order.CustomerEmail);
    }

    private async Task SeedDatabaseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ChaloStoreDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        if (!await db.Products.AnyAsync())
        {
            db.Products.Add(new Product { Id = 1, Sku = "SKU-001", Name = "Laptop", Stock = 100 });
            await db.SaveChangesAsync();
        }
    }
}
