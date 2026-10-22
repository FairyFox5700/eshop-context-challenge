using Eshop.Domain;
using Eshop.Legacy;

namespace Eshop.Application;

public sealed class CalculateCheckoutHandler
{
    private readonly LegacyDiscountCalculator _discountCalculator;

    public CalculateCheckoutHandler(
        LegacyDiscountCalculator discountCalculator)
    {
        _discountCalculator = discountCalculator;
    }

    public Task<CheckoutResult> HandleAsync(
        CalculateCheckoutCommand command,
        CancellationToken cancellationToken)
    {
        var subtotal = command.Cart.Items.Sum(item => item.Total);

        var discount = command.Coupon is null
            ? 0m
            : _discountCalculator.CalculateDiscount(
                subtotal,
                command.Coupon.Percentage);

        var total =
            subtotal +
            command.Cart.ShippingCost -
            discount;

        CheckoutResult result = new CheckoutResult.Completed(
            Subtotal: subtotal,
            Discount: discount,
            Shipping: command.Cart.ShippingCost,
            Total: total);

        return Task.FromResult(result);
    }
}
