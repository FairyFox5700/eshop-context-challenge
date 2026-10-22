using Eshop.Application;
using Eshop.Domain;

namespace Eshop.ChallengeTests;

public sealed class CheckoutChallengeTests
{
    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public async Task Coupon_does_not_discount_gift_cards()
    {
        var cart = ChallengeFixture.CreateCart(
        [
            new CartItem("MOUSE-01", ProductType.Merchandise, 20m, 1),
            new CartItem("GIFT-100", ProductType.GiftCard, 100m, 1)
        ]);

        var result = await ChallengeFixture.CreateHandler().HandleAsync(
            new CalculateCheckoutCommand(
                cart,
                ChallengeFixture.CreateCoupon()),
            CancellationToken.None);

        Assert.Equal(
            new CheckoutResult.Completed(
                Subtotal: 120m,
                Discount: 10m,
                Shipping: 10m,
                Total: 120m),
            result);
    }

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public async Task Coupon_respects_maximum_discount()
    {
        var cart = ChallengeFixture.CreateCart(
        [
            new CartItem("LAPTOP-01", ProductType.Merchandise, 1_000m, 1)
        ], shipping: 0m);

        var result = await ChallengeFixture.CreateHandler().HandleAsync(
            new CalculateCheckoutCommand(
                cart,
                ChallengeFixture.CreateCoupon(maximumDiscount: 50m)),
            CancellationToken.None);

        Assert.Equal(
            new CheckoutResult.Completed(
                Subtotal: 1_000m,
                Discount: 50m,
                Shipping: 0m,
                Total: 950m),
            result);
    }

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public async Task Expired_coupon_returns_expired_result()
    {
        var cart = ChallengeFixture.CreateCart(
        [
            new CartItem("MOUSE-01", ProductType.Merchandise, 20m, 1)
        ]);

        var result = await ChallengeFixture.CreateHandler().HandleAsync(
            new CalculateCheckoutCommand(
                cart,
                ChallengeFixture.CreateCoupon(
                    validUntil: ChallengeFixture.Today.AddDays(-1))),
            CancellationToken.None);

        Assert.IsType<CheckoutResult.ExpiredCoupon>(result);
    }

    [Fact]
    [Trait("Category", "CheckoutChallenge")]
    public async Task Coupon_is_valid_on_its_final_day()
    {
        var cart = ChallengeFixture.CreateCart(
        [
            new CartItem("MOUSE-01", ProductType.Merchandise, 20m, 1)
        ]);

        var result = await ChallengeFixture.CreateHandler().HandleAsync(
            new CalculateCheckoutCommand(
                cart,
                ChallengeFixture.CreateCoupon(
                    validUntil: ChallengeFixture.Today)),
            CancellationToken.None);

        Assert.Equal(
            new CheckoutResult.Completed(
                Subtotal: 20m,
                Discount: 10m,
                Shipping: 10m,
                Total: 20m),
            result);
    }
}
