using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = String.Empty;

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public Guid? CategoryId { get; private set; }
    public Category? Category { get; private set; }

    private Product()
    {

    }

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("name");
        }

        if (price <= 0)
        {
            throw new ArgumentException($"Price {price}");
        }

        if (stock < 0)
        {
            throw new ArgumentException($"Stock {stock}");
        }

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Stock = stock;
    }


    public void Update(string name, decimal price, int stock, Guid? categoryId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("name");
        }

        if (price <= 0)
        {
            throw new ArgumentException($"Price {price}");
        }

        if (stock < 0)
        {
            throw new ArgumentException($"Stock {stock}");
        }

        Name = name;
        Price = price;
        Stock = stock;

        AssignCategory(categoryId);
    }

    public void UpdateStock(int amount)
    {
        if (Stock + amount < 0)
        {
            throw new InvalidOperationException("Insufficient stock");
        }

        Stock += amount;
    }

    public void AssignCategory(Guid? categoryId)
    {
        if(categoryId == Guid.Empty)
        {
            throw new ArgumentException("CategoryId cannot be empty", nameof(categoryId));
        }

        CategoryId = categoryId;
    }
}
