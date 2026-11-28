using MediatR;
using SovereignStore.Domain.Entities;
using SovereignStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders.Commands;


public record CreateOrderItemRequest(Guid ProductId, int Quantity);
public record CreateOrderCommand(string? Notes, List<CreateOrderItemRequest> Items) : IRequest<Guid>;
