namespace Domain.Orders;

public class OrderItem
{
    public Guid Id { get; private set; }
    public string ProductCode { get; private set; } = default!;
    public int Quantity { get; private set; }

    private OrderItem() { }

    public OrderItem(string productCode, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("Product code is required.", nameof(productCode));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        Id = Guid.NewGuid();
        ProductCode = productCode;
        Quantity = quantity;
    }
}
