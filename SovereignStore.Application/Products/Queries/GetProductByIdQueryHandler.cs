using MediatR;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Application.Products.DTOs;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Domain.Entities;
using SovereignStore.Application.Common;

namespace SovereignStore.Application.Products.Queries;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{

    private readonly IAppDbContext _context;

    public GetProductByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
             .AsNoTracking()
             .Where(p => p.Id == request.Id)
             .Select(p => new ProductDto(
                 p.Id,
                 p.Name,
                 p.Price,
                 p.Stock,
                 p.CategoryId,
                 p.Category != null ? p.Category.Name : null))
             .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            throw new NotFoundException(nameof(Product), request.Id);
        }

        return product;
    }
}
