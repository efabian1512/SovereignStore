using MediatR;
using SovereignStore.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace SovereignStore.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IAppDbContext _context;

    public UpdateProductCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return false;
        }

        // Update properties
        product.Update(request.Name, request.Price, request.Stock);

        await _context.SaveChangesAsync(cancellationToken);

        return true;

    }
}
