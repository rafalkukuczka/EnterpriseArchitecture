using MediatR;

namespace Application.Orders.Commands;

public record CreateOrderCommand(List<CreateOrderItemDto> Items) : IRequest<Guid>;
public record CreateOrderItemDto(string ProductCode, int Quantity);
