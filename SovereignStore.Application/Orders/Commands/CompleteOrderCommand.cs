using MediatR;

namespace SovereignStore.Application.Orders.Commands;

public record CompleteOrderCommand(Guid OrderId) : IRequest;
