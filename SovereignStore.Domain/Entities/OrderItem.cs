using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }

    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    private OrderItem() { }

    internal OrderItem(Guid orderId, Product product, int quantity, decimal? unitPriceOverride = null)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        }

        var unitPrice = unitPriceOverride ?? product.Price;

        if (unitPrice <= 0)
        {
            throw new ArgumentException("Unit price must be greater than zero.", nameof(unitPriceOverride));
        }

        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = product.Id;
        ProductName = product.Name;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void AddQuantity(int additionalQuantity)
    {
        if(additionalQuantity <= 0)
        {
            throw new ArgumentException("Additional quantity must be greater than zero.", nameof(additionalQuantity));
        }

        Quantity += additionalQuantity;
    }
}
