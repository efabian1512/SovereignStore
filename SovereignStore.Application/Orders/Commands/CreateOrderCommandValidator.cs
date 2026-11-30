using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders.Commands;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(o => o.Items)
            .NotEmpty();

        RuleFor(o => o.Notes)
            .MaximumLength(500);

        RuleForEach(o => o.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        });


    }
}
