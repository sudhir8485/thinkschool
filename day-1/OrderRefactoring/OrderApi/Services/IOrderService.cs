using OrderApi.Contracts;

namespace OrderApi.Services;

public interface IOrderService
{
    Task<PlaceOrderResult> PlaceOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken);

    Task<OrderDetailsResponse> GetOrderByIdAsync(
        int id,
        CancellationToken cancellationToken);
}

public sealed record PlaceOrderResult(OrderResponse Response, bool Created);
