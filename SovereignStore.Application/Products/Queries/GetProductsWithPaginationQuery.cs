using MediatR;
using SovereignStore.Application.Common.Models;
using SovereignStore.Application.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Products.Queries;

public record GetProductsWithPaginationQuery : IRequest<PagedList<ProductDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchItem { get; init; }
    public string? SortBy { get; init; } // e.g., "price_desc", "name_asc"
}
