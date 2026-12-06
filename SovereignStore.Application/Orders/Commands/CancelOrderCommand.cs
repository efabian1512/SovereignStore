using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders;

public record CancelOrderCommand(Guid orderId) : IRequest;

