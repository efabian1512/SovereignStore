using MediatR;
using SovereignStore.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common;
using SovereignStore.Domain.Entities;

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
            throw new NotFoundException(nameof(Product), request.Id);
        }

        if (request.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                    .AsNoTracking()
                    .AnyAsync(c => c.Id == request.CategoryId.Value, cancellationToken);

            if (!categoryExists)
            {
                throw new NotFoundException(nameof(Category), request.CategoryId.Value);
            }
        }


        // Update properties
        product.Update(
            request.Name, 
            request.Price, 
            request.Stock,
            request.CategoryId);

        await _context.SaveChangesAsync(cancellationToken);

        return true;

    }
}
