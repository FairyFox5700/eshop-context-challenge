using Eshop.Application;
using Eshop.Domain;

namespace Eshop.Pricing;

public sealed class StandardCouponDiscountPolicy : ICouponDiscountPolicy
{
    public decimal CalculateDiscount(
        IReadOnlyCollection<CartItem> items,
        Coupon coupon)
    {
        var eligibleSubtotal = items
            .Where(item => item.ProductType == ProductType.Merchandise)
            .Sum(item => item.Total);
        var percentageDiscount =
            eligibleSubtotal * coupon.Percentage / 100m;

        return Math.Min(
            percentageDiscount,
            coupon.MaximumDiscount);
    }
}
