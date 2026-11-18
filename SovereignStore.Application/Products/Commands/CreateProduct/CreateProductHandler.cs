using MediatR;
using SovereignStore.Domain.Interfaces;
using SovereignStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {

        private readonly IProductRepository _productRepository;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            // Business logic goes here (mapping to Domain, saving via repository, etc.)
            // For now, we simulate returning a new ID:

            var product = new Product(request.Name, request.Price, request.Stock);

            await _productRepository.AddAsync(product, cancellationToken);

            return product.Id;
        }
    }
}
