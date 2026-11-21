using MediatR;

namespace SovereignStore.Application.Products.Commands;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    decimal Price,
    int Stock,
    Guid? CategoryId = null
    ) : IRequest<bool>;
