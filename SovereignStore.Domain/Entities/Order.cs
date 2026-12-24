using SovereignStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public DateTime OrderDateUtc { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? Notes { get; private set; }

    public Guid? UserId { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(string? notes = null, DateTime? orderDateUtc = null)
    {
        Id = Guid.NewGuid();
        OrderDateUtc = orderDateUtc ?? DateTime.UtcNow;
        Status = OrderStatus.Pending;
        TotalAmount = 0m;
        Notes = notes?.Trim();
    }

    public void AddItem(Product product, int quantity, decimal? unitPriceOverride = null)
    {
        if (Status != OrderStatus.Pending) 
        {
            throw new InvalidOperationException("Items can only be added to a pending order");
        }

        ArgumentNullException.ThrowIfNull(product);

        if (quantity <=0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
        }

        product.UpdateStock(-quantity);

        var finalPrice = unitPriceOverride ?? product.Price;
        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id && i.UnitPrice == finalPrice);
        
        if(existingItem is not null)
        {
            existingItem.AddQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(Id, product, quantity, unitPriceOverride));
        }

        RecalculateTotal();
    }

    public void Complete()
    {
        if(!_items.Any())
        {
            throw new InvalidOperationException("Cannot complete an order with no items.");
        }

        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot complete a cancelled order.");
        }

        Status = OrderStatus.Completed;
    }

    public void Cancel(IEnumerable<Product> products)
    {
        if (Status == OrderStatus.Cancelled)
        {
            return;
        }

        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("Cannot cancel a completed order.");
        }

        var productMap = products.ToDictionary(p => p.Id);
        foreach (var item in _items)
        {
            if (productMap.TryGetValue(item.ProductId, out var product))
            {
                product.UpdateStock(item.Quantity);
            }
        }

        Status = OrderStatus.Cancelled;
    }

    public void AssignUser(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User cannot be empty", nameof(userId));
        }

        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("User can only be assigned to pending orders.");
        }

        if (UserId.HasValue && UserId.Value != userId)
        {
            throw new InvalidOperationException("Order is already assigned to a different user.");
        }

        UserId = userId;
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(i => i.LineTotal);
    }
}
