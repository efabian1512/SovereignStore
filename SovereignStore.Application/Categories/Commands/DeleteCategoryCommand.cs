using MediatR;
using Microsoft.EntityFrameworkCore;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;


namespace SovereignStore.Application.Categories.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly IAppDbContext _context;

    public DeleteCategoryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
      
        var category = await _context.Categories.FindAsync([request.Id], cancellationToken);

        if (category == null)
        {
            return false;
        }

        var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == request.Id, cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException("Cannot delete a category that has products assigned.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
