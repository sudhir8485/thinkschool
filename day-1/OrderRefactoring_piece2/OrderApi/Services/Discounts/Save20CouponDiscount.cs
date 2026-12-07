namespace OrderApi.Services.Discounts;

public sealed class Save20CouponDiscount : IDiscountStrategy
{
    public string CouponCode => "SAVE20";

    public decimal CalculateDiscount(decimal subtotal) => Math.Min(20m, subtotal);
}
