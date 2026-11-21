using MediatR;

namespace SovereignStore.Application.Products.Commands;

public record CreateProductCommand(
    string Name, 
    decimal Price, 
    int Stock,
    Guid? CategoryId = null
    ) : IRequest<Guid>;
