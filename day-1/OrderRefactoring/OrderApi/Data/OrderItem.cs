namespace OrderApi.Data;

public sealed class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string Sku { get; set; } = "";

    public string Name { get; set; } = "";

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
