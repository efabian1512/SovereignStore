namespace SovereignStore.Application.Products.Commands.UpdateProduct;

public record UpdateProductRequest(string Name, decimal Price, int Stock, Guid? CategoryId = null);

