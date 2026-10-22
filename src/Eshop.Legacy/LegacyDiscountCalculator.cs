namespace Eshop.Legacy;

[Obsolete("Use ICouponDiscountPolicy.")]
public sealed class LegacyDiscountCalculator
{
    public decimal CalculateDiscount(
        decimal subtotal,
        decimal percentage)
    {
        return subtotal * percentage / 100m;
    }
}
