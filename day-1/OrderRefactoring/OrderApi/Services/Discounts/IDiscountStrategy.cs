namespace OrderApi.Services.Discounts;

/// <summary>
/// A single coupon discount rule. Add a new coupon by adding a new implementation
/// and registering it in Program.cs; OrderService does not change.
/// </summary>
public interface IDiscountStrategy
{
    /// <summary>The exact (case-sensitive) coupon code this rule handles.</summary>
    string CouponCode { get; }

    /// <summary>Returns the discount for the given subtotal. Never more than the subtotal.</summary>
    decimal CalculateDiscount(decimal subtotal);
}
