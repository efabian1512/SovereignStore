using SovereignStore.Domain.Enums;


namespace SovereignStore.Application.Orders.DTOs;
public record OrderDto(
    Guid Id, 
    DateTime OrderDateUtc, 
    OrderStatus Status,
    decimal TotalAmount,
    string? Notes, 
    IReadOnlyCollection<OrderItemDto> Items
);