using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders.Commands;

public class CompleteOrderHandler : IRequestHandler<CompleteOrderCommand>
{
    private readonly IAppDbContext _context;

    public CompleteOrderHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CompleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
              .Include(o => o.Items)
              .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if(order is null)
        {
            throw new KeyNotFoundException($"Order with ID '{request.OrderId}' was not found");
        }

        order.Complete();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
