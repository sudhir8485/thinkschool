using OrderApi.Contracts;
using OrderApi.Data;
using OrderApi.Repositories;
using OrderApi.Services;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task PlaceOrderAsync_SumsEveryLineItemWithoutLegacyOffByOneError()
    {
        var service = new OrderService(new FakeOrderRepository());

        var result = await service.PlaceOrderAsync(
            new CreateOrderRequest
            {
                Customer = new CustomerRequest { Name = "Alex" },
                Items =
                [
                    new CreateOrderItemRequest
                    {
                        Sku = "BOOK-001",
                        Price = 100m,
                        Quantity = 1
                    },
                    new CreateOrderItemRequest
                    {
                        Sku = "BOOK-002",
                        Price = 100m,
                        Quantity = 1
                    }
                ]
            },
            CancellationToken.None);

        Assert.Equal(2, result.Response.ItemCount);
        Assert.Equal(200m, result.Response.Subtotal);
        Assert.Equal(0m, result.Response.Discount);
        Assert.Equal(16m, result.Response.Tax);
        Assert.Equal(12.50m, result.Response.Shipping);
        Assert.Equal(228.50m, result.Response.Total);
    }

    [Fact]
    public async Task PlaceOrderAsync_AppliesFixedSubtotalDiscountInsteadOfChangingTax()
    {
        var service = new OrderService(new FakeOrderRepository());

        var result = await service.PlaceOrderAsync(
            CreateRequest(price: 100m, quantity: 1, coupon: "SAVE10"),
            CancellationToken.None);

        Assert.Equal(100m, result.Response.Subtotal);
        Assert.Equal(10m, result.Response.Discount);
        Assert.Equal(7.20m, result.Response.Tax);
        Assert.Equal(20m, result.Response.Shipping);
        Assert.Equal(117.20m, result.Response.Total);
    }

    [Fact]
    public async Task PlaceOrderAsync_AddsItemsToAnExistingOrderInsteadOfOnlyChangingItsTotal()
    {
        var existingOrder = new Order
        {
            Id = 1,
            CustomerName = "Alex",
            Status = "NEW",
            Subtotal = 100m,
            Tax = 8m,
            Shipping = 20m,
            Total = 128m,
            Items =
            [
                new OrderItem
                {
                    Id = 1,
                    Sku = "BOOK-001",
                    Name = "Existing item",
                    UnitPrice = 100m,
                    Quantity = 1
                }
            ]
        };
        var repository = new FakeOrderRepository([existingOrder]);
        var service = new OrderService(repository);

        var result = await service.PlaceOrderAsync(
            CreateRequest(price: 50m, quantity: 1, coupon: "SAVE10"),
            CancellationToken.None);

        Assert.False(result.Created);
        Assert.Equal("PENDING", result.Response.Status);
        Assert.Equal(2, result.Response.ItemCount);
        Assert.Equal(150m, result.Response.Subtotal);
        Assert.Equal(10m, result.Response.Discount);
        Assert.Equal(11.20m, result.Response.Tax);
        Assert.Equal(12.50m, result.Response.Shipping);
        Assert.Equal(163.70m, result.Response.Total);
        Assert.Equal(2, result.Response.DatabaseLineCount);
    }

    [Fact]
    public async Task PlaceOrderAsync_RejectsAnOrderWithoutItems()
    {
        var service = new OrderService(new FakeOrderRepository());
        var request = new CreateOrderRequest
        {
            Customer = new CustomerRequest { Name = "Alex" },
            Items = []
        };

        var exception = await Assert.ThrowsAsync<OrderValidationException>(() =>
            service.PlaceOrderAsync(request, CancellationToken.None));

        Assert.Contains("At least one order item", exception.Message);
    }

    private static CreateOrderRequest CreateRequest(
        decimal price,
        int quantity,
        string? coupon = null) =>
        new()
        {
            Customer = new CustomerRequest { Name = "Alex" },
            Items =
            [
                new CreateOrderItemRequest
                {
                    Sku = "BOOK-001",
                    Name = "Example book",
                    Price = price,
                    Quantity = quantity
                }
            ],
            Coupon = coupon
        };

    private sealed class FakeOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders;

        public FakeOrderRepository(IEnumerable<Order>? orders = null)
        {
            _orders = orders?.ToList() ?? [];
        }

        public Task<Order?> GetOpenOrderAsync(
            string customerName,
            CancellationToken cancellationToken) =>
            Task.FromResult(_orders.FirstOrDefault(order =>
                order.CustomerName == customerName && order.Status == "NEW"));

        public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult(_orders.FirstOrDefault(order => order.Id == id));

        public Task<int> CountOrdersForCustomerAsync(
            string customerName,
            CancellationToken cancellationToken) =>
            Task.FromResult(_orders.Count(order => order.CustomerName == customerName));

        public Task<(int OrderCount, int LineCount)> GetCountsAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult((
                _orders.Count,
                _orders.Sum(order => order.Items.Count)));

        public Task<IReadOnlyList<Order>> GetRecentOrdersAsync(
            int count,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Order>>(
                _orders.OrderByDescending(order => order.CreatedAt).Take(count).ToList());

        public void Add(Order order)
        {
            order.Id = _orders.Count + 1;
            _orders.Add(order);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
