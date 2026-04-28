using Application.Orders.Commands;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Application.Tests;

public class CreateOrderHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Order_And_Outbox_Message()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new AppDbContext(options);
        var handler = new CreateOrderHandler(db);

        var command = new CreateOrderCommand(new List<CreateOrderItemDto>
        {
            new("PLC-001", 5),
            new("SCADA-002", 2)
        });

        var orderId = await handler.Handle(command, CancellationToken.None);

        var order = await db.Orders.Include(x => x.Items).FirstAsync(x => x.Id == orderId);
        order.Items.Should().HaveCount(2);
        db.OutboxMessages.Should().ContainSingle(x => x.Type == "OrderCreatedEvent");
    }

    [Fact]
    public async Task Handle_Should_Reject_Empty_Order()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new AppDbContext(options);
        var handler = new CreateOrderHandler(db);

        var action = async () => await handler.Handle(new CreateOrderCommand(new List<CreateOrderItemDto>()), CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Order must contain at least one item.");
    }
}
