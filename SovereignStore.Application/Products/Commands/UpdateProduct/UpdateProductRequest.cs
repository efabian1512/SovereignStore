using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Products.Commands.UpdateProduct;

public record UpdateProductRequest(string Name, decimal Price, int Stock);

