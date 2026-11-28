using FluentValidation;
using MediatR;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Categories.Commands;

public record UpdateCategoryCommand(Guid Id, string Name, string? Description) : IRequest;

public record UpdateCategoryRequest(string Name, string? Description);

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(v => v.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }


}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCategoryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
                .FindAsync([request.Id], cancellationToken);

        if (category is null)
        {
            throw new NotFoundException(nameof(Category), request.Id);
        }

        category.Update(request.Name, request.Description);
        await _context.SaveChangesAsync(cancellationToken);
    }
}