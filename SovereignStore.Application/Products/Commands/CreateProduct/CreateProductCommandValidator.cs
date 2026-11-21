using FluentValidation;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SovereignStore.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Product name is required")
                .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");

            RuleFor(p => p.Price)
              .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(p => p.Stock)
           .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");

            RuleFor(p => p.CategoryId)
                .NotEqual(Guid.Empty)
                .When(p => p.CategoryId.HasValue)
                .WithMessage("CategoryId cannot be an empty GUID.");
        }
    }
}
