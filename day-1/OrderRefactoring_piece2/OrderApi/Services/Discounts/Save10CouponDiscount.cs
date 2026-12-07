namespace OrderApi.Services.Discounts;

public sealed class Save10CouponDiscount : IDiscountStrategy
{
    public string CouponCode => "SAVE10";

    public decimal CalculateDiscount(decimal subtotal) => Math.Min(10m, subtotal);
}
