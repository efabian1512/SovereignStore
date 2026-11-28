using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Orders.DTOs;

/*Create OrderItemDto (fields: ProductId, ProductName, UnitPrice, Quantity, LineTotal) and OrderDto (fields: Id, OrderDateUtc, Status, TotalAmount, Notes, Items).*/
public record OrderItemDto(Guid ProductId, string ProductName, decimal UnitPrice, decimal LineTotal);

