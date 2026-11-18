using MediatR;
using SovereignStore.Application.Categories.Commands;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Categories
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        private readonly IAppDbContext _context;

        public CreateCategoryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new Category(request.Name, request.Description);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync(cancellationToken);

            return category.Id;
        }
    }
}
