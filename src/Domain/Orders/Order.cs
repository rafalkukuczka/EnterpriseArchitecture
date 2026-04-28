using Domain.Common;
using Domain.Events;

namespace Domain.Orders;

public class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items;

    private Order() { }

    public static Order Create()
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow
        };

        order.Raise(new OrderCreatedEvent(order.Id, DateTime.UtcNow));
        return order;
    }

    public void AddItem(string productCode, int quantity)
    {
        _items.Add(new OrderItem(productCode, quantity));
    }
}
