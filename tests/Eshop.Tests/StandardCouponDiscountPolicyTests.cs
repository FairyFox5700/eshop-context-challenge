using Eshop.Domain;
using Eshop.Pricing;

namespace Eshop.Tests;

public sealed class StandardCouponDiscountPolicyTests
{
    [Fact]
    public void CalculateDiscount_applies_percentage_to_merchandise()
    {
        CartItem[] items =
        [
            new("MOUSE-01", ProductType.Merchandise, 20m, 1)
        ];

        var coupon = CreateCoupon();
        var sut = new StandardCouponDiscountPolicy();

        var discount = sut.CalculateDiscount(items, coupon);

        Assert.Equal(10m, discount);
    }

    [Fact]
    public void CalculateDiscount_excludes_gift_cards()
    {
        CartItem[] items =
        [
            new("MOUSE-01", ProductType.Merchandise, 20m, 1),
            new("GIFT-100", ProductType.GiftCard, 100m, 1)
        ];

        var coupon = CreateCoupon();
        var sut = new StandardCouponDiscountPolicy();

        var discount = sut.CalculateDiscount(items, coupon);

        Assert.Equal(10m, discount);
    }

    [Fact]
    public void CalculateDiscount_respects_maximum_discount()
    {
        CartItem[] items =
        [
            new("LAPTOP-01", ProductType.Merchandise, 1_000m, 1)
        ];

        var coupon = CreateCoupon(maximumDiscount: 50m);
        var sut = new StandardCouponDiscountPolicy();

        var discount = sut.CalculateDiscount(items, coupon);

        Assert.Equal(50m, discount);
    }

    private static Coupon CreateCoupon(decimal maximumDiscount = 100m) =>
        new(
            "HALF",
            Percentage: 50m,
            ValidUntil: new DateOnly(2026, 12, 31),
            MaximumDiscount: maximumDiscount);
}
