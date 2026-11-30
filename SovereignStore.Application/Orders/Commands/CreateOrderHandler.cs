using MediatR;
using SovereignStore.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Domain.Entities;
using SovereignStore.Application.Common;

namespace SovereignStore.Application.Orders.Commands;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IAppDbContext _context;

    public CreateOrderHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Collect all unique ProductIds from the incoming order items
        var productIds = request.Items
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        // 2. Fetch those products from the database in ONE query (tracked so stock updates save)
        var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, cancellationToken);

        // 3. Create the Order aggregate root
        var order = new Order(request.Notes);

        // 4. Loop through each requested item, verify existence, and build OrderItems using DB data
        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                throw new NotFoundException(nameof(Product), item.ProductId);
            }

            product.UpdateStock(-item.Quantity);

            // Always use product.Name and product.Price from the DB (never trust client prices)
            order.AddItem(product, item.Quantity);
        }

        // 5. Persist the Order (EF Core automatically inserts its OrderItems too)
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
