using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Application.Queries;

namespace SovereignStore.Application.Queries;

public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
public class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    private readonly IAppDbContext _context;

    public GetCategoriesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync(cancellationToken);
    }
}

