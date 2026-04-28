namespace Contracts.Orders;

public record OrderDto(Guid Id, DateTime CreatedAtUtc, List<OrderItemDto> Items);
public record OrderItemDto(string ProductCode, int Quantity);
