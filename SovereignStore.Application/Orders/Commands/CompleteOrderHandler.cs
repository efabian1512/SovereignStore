using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;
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
              .FirstOrDefaultAsync(o => o.Id == request.orderId, cancellationToken);

        if(order is null)
        {
           throw new NotFoundException(nameof(Order), request.orderId);
        }

        order.Complete();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
