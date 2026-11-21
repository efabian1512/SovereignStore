using MediatR;
using SovereignStore.Domain.Interfaces;
using SovereignStore.Domain.Entities;
using SovereignStore.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common;


namespace SovereignStore.Application.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {

        private readonly IAppDbContext _context;

        public CreateProductHandler(IAppDbContext context)
        {
          _context = context;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {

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
            // Business logic goes here (mapping to Domain, saving via repository, etc.)
            // For now, we simulate returning a new ID:

            var product = new Product(request.Name, request.Price, request.Stock);
            product.AssignCategory(request.CategoryId);

            await _context.Products.AddAsync(product, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
    }
}
