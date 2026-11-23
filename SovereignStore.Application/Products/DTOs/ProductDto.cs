using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Products.DTOs;
public record ProductDto(
    Guid Id, 
    string Name, 
    decimal Price, 
    int Stock,
    Guid? CategoryId = null,
    string? CategoryName = null
    );


