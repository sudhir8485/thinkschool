using OrderApi.Contracts;
using OrderApi.Data;
using OrderApi.Repositories;
using OrderApi.Services.Discounts;

namespace OrderApi.Services;

public sealed class OrderService(
    IOrderRepository orderRepository,
    IEnumerable<IDiscountStrategy> discountStrategies) : IOrderService
{
    private const decimal TaxRate = 0.08m;
    private const int RecentOrderLimit = 20;

    public async Task<PlaceOrderResult> PlaceOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        var customer = request.Customer!;
        var customerName = customer.Name!.Trim();
        var items = request.Items!.Select(item => item!).ToList();
        var requestSubtotal = items.Sum(item => item.Price * item.Quantity);
        var requestDiscount = CalculateDiscount(request.Coupon, requestSubtotal);
        var existingOrdersForCustomer = await orderRepository.CountOrdersForCustomerAsync(
            customerName,
            cancellationToken);
        var order = await orderRepository.GetOpenOrderAsync(
            customerName,
            cancellationToken);
        var created = order is null;

        if (order is null)
        {
            order = new Order
            {
                CustomerName = customerName,
                Address = customer.Address?.Line1?.Trim() ?? "",
                PostalCode = customer.Address?.Zip?.Trim() ?? "",
                CreatedAt = DateTime.UtcNow
            };
            orderRepository.Add(order);
        }

        order.Items.AddRange(items.Select(item => new OrderItem
        {
            Sku = item.Sku!.Trim(),
            Name = item.Name?.Trim() ?? "",
            UnitPrice = item.Price,
            Quantity = item.Quantity
        }));

        order.Subtotal += requestSubtotal;
        order.Discount += requestDiscount;
        order.Tax = decimal.Round((order.Subtotal - order.Discount) * TaxRate, 2);
        order.Shipping = CalculateShipping(order.Subtotal);
        order.Total = order.Subtotal - order.Discount + order.Tax + order.Shipping;

        if (!created)
        {
            order.Status = "PENDING";
        }

        await orderRepository.SaveChangesAsync(cancellationToken);

        var counts = await orderRepository.GetCountsAsync(cancellationToken);
        var recentOrders = await orderRepository.GetRecentOrdersAsync(
            RecentOrderLimit,
            cancellationToken);
        var response = new OrderResponse(
            order.Id,
            order.CustomerName,
            order.Address,
            order.PostalCode,
            order.Status,
            order.Items.Count,
            order.Subtotal,
            order.Discount,
            order.Tax,
            order.Shipping,
            order.Total,
            counts.OrderCount,
            counts.LineCount,
            existingOrdersForCustomer,
            recentOrders.Select(MapRecentOrder).ToList());

        return new PlaceOrderResult(response, created);
    }

    public async Task<OrderDetailsResponse> GetOrderByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            throw new OrderNotFoundException(id);
        }

        return new OrderDetailsResponse(
            order.Id,
            order.CustomerName,
            order.Address,
            order.PostalCode,
            order.Status,
            order.Subtotal,
            order.Discount,
            order.Tax,
            order.Shipping,
            order.Total,
            order.CreatedAt,
            order.Items.Select(item => new OrderItemResponse(
                item.Id,
                item.Sku,
                item.Name,
                item.UnitPrice,
                item.Quantity)).ToList());
    }

    private decimal CalculateDiscount(string? coupon, decimal subtotal)
    {
        if (coupon is null)
        {
            return 0m;
        }

        var strategy = discountStrategies.FirstOrDefault(
            candidate => string.Equals(candidate.CouponCode, coupon, StringComparison.Ordinal));

        return strategy?.CalculateDiscount(subtotal) ?? 0m;
    }

    private static decimal CalculateShipping(decimal subtotal) =>
        subtotal > 500m ? 0m :
        subtotal > 100m ? 12.50m :
        20m;

    private static void ValidateRequest(CreateOrderRequest request)
    {
        if (request.Customer is null ||
            string.IsNullOrWhiteSpace(request.Customer.Name) ||
            request.Customer.Name.Trim().Length < 2)
        {
            throw new OrderValidationException("A customer name of at least two characters is required.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new OrderValidationException("At least one order item is required.");
        }

        for (var index = 0; index < request.Items.Count; index++)
        {
            var item = request.Items[index];
            if (item is null)
            {
                throw new OrderValidationException($"Order item at position {index + 1} is required.");
            }

            if (string.IsNullOrWhiteSpace(item.Sku))
            {
                throw new OrderValidationException($"Order item at position {index + 1} needs a SKU.");
            }

            if (item.Price < 0)
            {
                throw new OrderValidationException($"Order item at position {index + 1} cannot have a negative price.");
            }

            if (item.Quantity < 1)
            {
                throw new OrderValidationException($"Order item at position {index + 1} must have a positive quantity.");
            }
        }
    }

    private static RecentOrderResponse MapRecentOrder(Order order) =>
        new(order.Id, order.CustomerName, order.Status, order.Total, order.CreatedAt);
}

public sealed class OrderValidationException(string message) : Exception(message);

public sealed class OrderNotFoundException(int id)
    : Exception($"Order with ID {id} was not found.");
