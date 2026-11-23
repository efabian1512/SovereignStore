using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common.Interfaces; // Or your IApplicationDbContext location
using SovereignStore.Application.Common.Models;
using SovereignStore.Application.Products.DTOs;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace SovereignStore.Application.Products.Queries;

public class GetProductWithPaginationHandler : IRequestHandler<GetProductsWithPaginationQuery, PagedList<ProductDto>>
{

    private readonly IAppDbContext _context;

    public GetProductWithPaginationHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<ProductDto>> Handle(
        GetProductsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Base Query with AsNoTracking for read-only performance
        var query = _context.Products.AsNoTracking();

        // 2.Apply Search / Filtering(if SearchTerm is present)
        if (!string.IsNullOrWhiteSpace(request.SearchItem))
        {
            var term = request.SearchItem.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }

        // 3. Apply Dynamic Sorting

        query = request.SortBy?.Trim().ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name_asc" => query.OrderBy(p => p.Name),
            "name_desc" => query.OrderByDescending(p => p.Name),
            _ => query.OrderBy(p => p.Id) // Default fallback sort
        };

        // 4. Project Entity directly to ProductDto matching your constructor pattern
        var projectedQuery = query.Select(p => new ProductDto(
            p.Id, 
            p.Name, 
            p.Price, 
            p.Stock,
            p.CategoryId,
            p.Category != null ? p.Category.Name : null
            ));

        // 5. Execute pagination using PagedList<T>.CreateAsync
        return await PagedList<ProductDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

}
