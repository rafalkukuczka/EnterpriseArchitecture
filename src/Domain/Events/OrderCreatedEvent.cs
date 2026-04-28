using Domain.Common;

namespace Domain.Events;

public record OrderCreatedEvent(Guid OrderId, DateTime OccurredOnUtc) : IDomainEvent;
