using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Orders.Commands;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IAppDbContext _context;

    public CancelOrderHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.orderId, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException(nameof(Order), request.orderId);
        }

        var productIds = order.Items
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);


        order.Cancel(products);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
