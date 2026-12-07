using System.ComponentModel.DataAnnotations;

namespace OrderApi.Contracts;

public sealed class CreateOrderRequest
{
    [Required]
    public CustomerRequest? Customer { get; init; }

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest?>? Items { get; init; } = [];

    public string? Coupon { get; init; }
}

public sealed class CustomerRequest
{
    [Required]
    [MinLength(2)]
    public string? Name { get; init; }

    public AddressRequest? Address { get; init; }
}

public sealed class AddressRequest
{
    public string? Line1 { get; init; }

    public string? Zip { get; init; }
}

public sealed class CreateOrderItemRequest
{
    [Required]
    public string? Sku { get; init; }

    public string? Name { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}
