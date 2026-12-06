
using MediatR;
using SovereignStore.Application.Common.Models;

namespace SovereignStore.Application.Orders.Queries;

public class GetOrdersWithPaginationQuery : IRequest<PagedList<OrderDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Status { get; init; } // e.g., "Pending", "Completed", "Cancelled"
    public string? SortBy { get; set; } // e.g., "date_desc", "total_desc"
}
