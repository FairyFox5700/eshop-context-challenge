namespace Eshop.Domain;

public sealed record Cart(
    IReadOnlyCollection<CartItem> Items,
    decimal ShippingCost);
