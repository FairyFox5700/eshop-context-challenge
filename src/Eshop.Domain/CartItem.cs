namespace Eshop.Domain;

public sealed record CartItem(
    string Sku,
    ProductType ProductType,
    decimal UnitPrice,
    int Quantity)
{
    public decimal Total => UnitPrice * Quantity;
}
