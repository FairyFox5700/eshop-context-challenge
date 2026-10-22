using Eshop.Application;
using Eshop.Domain;
using Eshop.Legacy;

namespace Eshop.Tests;

public sealed class CalculateCheckoutHandlerTests
{
    [Fact]
    public async Task HandleAsync_applies_coupon_to_merchandise()
    {
        var cart = new Cart(
            Items:
            [
                new CartItem(
                    "MOUSE-01",
                    ProductType.Merchandise,
                    UnitPrice: 20m,
                    Quantity: 1)
            ],
            ShippingCost: 10m);

        var coupon = new Coupon(
            "HALF",
            Percentage: 50m,
            ValidUntil: new DateOnly(2026, 12, 31),
            MaximumDiscount: 100m);

        var sut = new CalculateCheckoutHandler(
            new LegacyDiscountCalculator());

        var result = await sut.HandleAsync(
            new CalculateCheckoutCommand(cart, coupon),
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
