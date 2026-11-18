using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Products.Commands
{
    public record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<Guid>;

}
