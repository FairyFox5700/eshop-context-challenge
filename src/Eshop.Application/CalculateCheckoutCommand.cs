using Eshop.Domain;

namespace Eshop.Application;

public sealed record CalculateCheckoutCommand(
    Cart Cart,
    Coupon? Coupon);
