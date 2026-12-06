using MediatR;

namespace SovereignStore.Application.Orders.Queries;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto>;

public record OrderDto(
    Guid Id,
    DateTime OrderDateUtc,
    string Status,
    decimal TotalAmount,
    string? Notes,
    IReadOnlyList<OrderItemDto> Items);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);