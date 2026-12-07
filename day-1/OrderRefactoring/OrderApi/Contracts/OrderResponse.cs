namespace OrderApi.Contracts;

public sealed record OrderResponse(
    int Id,
    string CustomerName,
    string Address,
    string PostalCode,
    string Status,
    int ItemCount,
    decimal Subtotal,
    decimal Discount,
    decimal Tax,
    decimal Shipping,
    decimal Total,
    int DatabaseOrderCount,
    int DatabaseLineCount,
    int ExistingOrdersForCustomer,
    IReadOnlyList<RecentOrderResponse> RecentOrders);

public sealed record RecentOrderResponse(
    int Id,
    string CustomerName,
    string Status,
    decimal Total,
    DateTime CreatedAt);

public sealed record OrderDetailsResponse(
    int Id,
    string CustomerName,
    string Address,
    string PostalCode,
    string Status,
    decimal Subtotal,
    decimal Discount,
    decimal Tax,
    decimal Shipping,
    decimal Total,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemResponse> Items);

public sealed record OrderItemResponse(
    int Id,
    string Sku,
    string Name,
    decimal UnitPrice,
    int Quantity);
