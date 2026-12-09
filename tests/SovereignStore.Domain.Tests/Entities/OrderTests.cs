
using SovereignStore.Domain.Entities;
using SovereignStore.Domain.Enums;

namespace SovereignStore.Domain.Tests.Entities;

public class OrderTests
{
    private static Product CreateSampleProduct(int initialStock = 10)
    {
        return new Product("Sovereign Pen", 15.00m, initialStock);
    }

    [Fact]
    public void Complete_WhenOrderIsPendingWithItems_SetsStatusToCompleted()
    {
        // Arrange
        var product = CreateSampleProduct();
        var order = new Order();
        order.AddItem(product, 2);

        // Act
        order.Complete();

        // Assert
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public void Complete_WhenOrderHasNoItems_ThrowsInvalidOperationException()
    {
        // Arrange
        var order = new Order();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Complete());
    }

    [Fact]
    public void Complete_WhenOrderIsCancelled_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = CreateSampleProduct();
        var order = new Order();
        order.AddItem(product, 1);
        order.Cancel([product]);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Complete());
    }

    [Fact]
    public void Cancel_WhenOrderIsPending_SetsStatusToCancelledAndRestoresStock()
    {
        // Arrange
        var product = CreateSampleProduct(initialStock: 10);
        var order = new Order();
        order.AddItem(product, 3);

        // Act
        order.Cancel([product]);

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(10, product.Stock);
    }

    [Fact]
    public void Cancel_WhenOrderIsCompleted_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = CreateSampleProduct();
        var order = new Order();
        order.AddItem(product, 1);
        order.Complete();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Cancel([product]));
    }
}
