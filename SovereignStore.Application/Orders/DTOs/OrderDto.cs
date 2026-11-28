using SovereignStore.Domain.Entities;
using SovereignStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders.DTOs;
public record OrderDto(Guid Id, DateTime OrderDateUtc, OrderStatus Status, string? Notes, IReadOnlyCollection<OrderItem> Items);