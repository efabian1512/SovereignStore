using MediatR;
using SovereignStore.Application.Products.DTOs;

namespace SovereignStore.Application.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;

