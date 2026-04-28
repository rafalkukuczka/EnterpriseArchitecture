using Application.Abstractions;
using Contracts.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Orders.Queries;

public class GetOrderHandler : IRequestHandler<GetOrderQuery, OrderDto?>
{
    private readonly IAppDbContext _db;

    public GetOrderHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<OrderDto?> Handle(GetOrderQuery request, CancellationToken ct)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new OrderDto(
                x.Id,
                x.CreatedAtUtc,
                x.Items.Select(i => new OrderItemDto(i.ProductCode, i.Quantity)).ToList()))
            .FirstOrDefaultAsync(ct);
    }
}
