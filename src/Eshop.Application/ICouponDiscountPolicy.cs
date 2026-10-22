using Eshop.Domain;

namespace Eshop.Application;

public interface ICouponDiscountPolicy
{
    decimal CalculateDiscount(
        IReadOnlyCollection<CartItem> items,
        Coupon coupon);
}
