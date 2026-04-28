using Contracts.Orders;
using MediatR;

namespace Application.Orders.Queries;

public record GetOrderQuery(Guid Id) : IRequest<OrderDto?>;
