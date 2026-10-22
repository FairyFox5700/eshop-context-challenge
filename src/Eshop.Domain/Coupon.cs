namespace Eshop.Domain;

public sealed record Coupon(
    string Code,
    decimal Percentage,
    DateOnly ValidUntil,
    decimal MaximumDiscount);
