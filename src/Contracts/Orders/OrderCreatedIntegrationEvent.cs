namespace Contracts.Orders;

public record OrderCreatedIntegrationEvent(Guid OrderId, DateTime OccurredOnUtc);
