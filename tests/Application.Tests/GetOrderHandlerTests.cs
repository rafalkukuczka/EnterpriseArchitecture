using Application.Orders.Queries;
using Domain.Orders;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Application.Tests;

public class GetOrderHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Order_Dto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new AppDbContext(options);
        var order = Order.Create();
        order.AddItem("PLC-001", 5);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var handler = new GetOrderHandler(db);
        var result = await handler.Handle(new GetOrderQuery(order.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Items.Should().ContainSingle(x => x.ProductCode == "PLC-001" && x.Quantity == 5);
    }
}
