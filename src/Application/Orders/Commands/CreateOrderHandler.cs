using Application.Abstractions;
using Domain.Orders;
using MediatR;

namespace Application.Orders.Commands;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IAppDbContext _db;

    public CreateOrderHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");

        var order = Order.Create();

        foreach (var item in request.Items)
            order.AddItem(item.ProductCode, item.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        return order.Id;
    }
}
