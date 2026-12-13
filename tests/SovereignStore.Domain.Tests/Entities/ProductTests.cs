using SovereignStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Domain.Tests.Entities;

public class ProductTests
{
    private static Product CreateValidProduct(int stock = 10)
    {
        return new Product("Sovereign Pen", 15.00m, stock);
    }

    [Fact]
    public void Constructor_WithValidInputs_SetsPropertiesAndGeneratesId()
    {
        // Arrange
        var name = "Mechanical Keyboard";
        var price = 120.00m;
        var stock = 25;

        // Act
        var product = new Product(name, price, stock);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(name, product.Name);
        Assert.Equal(price, product.Price);
        Assert.Equal(stock, product.Stock);
        Assert.Null(product.CategoryId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ThrowsArgumentException(string invalidName)
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(invalidName, 10.00m, 5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_WithNonPositivePrice_ThrowsArgumentException(decimal invalidPrice)
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product("Notebook", invalidPrice, 5));
    }

    [Fact]
    public void Constructor_WithNegativeStock_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Product("Notebook", 10.00m, -1));
    }

    [Fact]
    public void UpdateStock_WhenStockStaysNonNegative_UpdatesStock()
    {
        // Arrange
        var product = CreateValidProduct(stock: 10);

        // Act
        product.UpdateStock(-4);

        // Assert
        Assert.Equal(6, product.Stock);
    }

    [Fact]
    public void UpdateStock_WhenResultWouldBeNegative_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = CreateValidProduct(stock: 3);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => product.UpdateStock(-5));
    }

    [Fact]
    public void AssignCategory_WithEmptyGuid_ThrowsArgumentException()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => product.AssignCategory(Guid.Empty));
    }

    [Fact]
    public void AssignCategory_WithValidGuid_SetsCategoryId()
    {
        // Arrange
        var product = CreateValidProduct();
        var categoryId = Guid.NewGuid();

        // Act
        product.AssignCategory(categoryId);

        // Assert
        Assert.Equal(categoryId, product.CategoryId);
    }
}
