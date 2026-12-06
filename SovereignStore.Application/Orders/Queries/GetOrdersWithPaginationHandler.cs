
using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Application.Common.Models;
using SovereignStore.Domain.Enums;

namespace SovereignStore.Application.Orders.Queries;

public class GetOrdersWithPaginationHandler : IRequestHandler<GetOrdersWithPaginationQuery, PagedList<OrderDto>>
{
    private readonly IAppDbContext _context;

    public GetOrdersWithPaginationHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<OrderDto>> Handle(GetOrdersWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Orders.AsNoTracking(); 
        
        if(!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<OrderStatus>(request.Status.Trim(), ignoreCase: true, out var status))
        {
            query = query.Where(o => o.Status == status);
        }

        query = request.SortBy?.Trim().ToLower() switch
        {
            "date_asc" => query.OrderBy(o => o.OrderDateUtc),
            "date_desc" => query.OrderByDescending(o => o.OrderDateUtc),
            "total_asc" => query.OrderBy(o => o.TotalAmount),
            "total_desc" => query.OrderByDescending(o => o.TotalAmount),
            _ => query.OrderByDescending(o => o.OrderDateUtc)
        };

        var projectedQuery = query.Select(o => new OrderDto(
            o.Id,
            o.OrderDateUtc,
            o.Status.ToString(),
            o.TotalAmount,
            o.Notes,
            o.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.UnitPrice * i.Quantity
                )).ToList()
            ));

        return await PagedList<OrderDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken
            );
    }
}

