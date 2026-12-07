using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OrderApi.Contracts;
using OrderApi.Data;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrdersApiIntegrationTests
{
    [Fact]
    public async Task PostOrder_CreatesAnOrderAndReturnsTypedTotals()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new CreateOrderRequest
        {
            Customer = new CustomerRequest
            {
                Name = "Alex Smith",
                Address = new AddressRequest
                {
                    Line1 = "123 Main Street",
                    Zip = "12345"
                }
            },
            Items =
            [
                new CreateOrderItemRequest
                {
                    Sku = "BOOK-001",
                    Name = "Example book",
                    Price = 100m,
                    Quantity = 2
                }
            ],
            Coupon = "SAVE10"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        Assert.Equal("Alex Smith", order.CustomerName);
        Assert.Equal(200m, order.Subtotal);
        Assert.Equal(10m, order.Discount);
        Assert.Equal(15.20m, order.Tax);
        Assert.Equal(12.50m, order.Shipping);
        Assert.Equal(217.70m, order.Total);
        Assert.Equal(1, order.DatabaseLineCount);

        var detailsResponse = await client.GetAsync($"/api/orders/{order.Id}");
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        var details = await detailsResponse.Content.ReadFromJsonAsync<OrderDetailsResponse>();
        Assert.NotNull(details);
        Assert.Single(details.Items);

        var invalidResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customer = new { name = "" },
            items = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);

        var nullBodyResponse = await client.PostAsJsonAsync<CreateOrderRequest?>(
            "/api/orders",
            null);
        Assert.Equal(HttpStatusCode.BadRequest, nullBodyResponse.StatusCode);

        var missingResponse = await client.GetAsync("/api/orders/9999");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    private sealed class OrderApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"orders-tests-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(
            Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<OrderDbContext>>();
                services.RemoveAll<OrderDbContext>();
                services.AddDbContext<OrderDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
