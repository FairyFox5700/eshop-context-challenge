namespace Eshop.Domain;

public abstract record CheckoutResult
{
    private CheckoutResult()
    {
    }

    public sealed record Completed(
        decimal Subtotal,
        decimal Discount,
        decimal Shipping,
        decimal Total) : CheckoutResult;

    public sealed record ExpiredCoupon : CheckoutResult;
}
