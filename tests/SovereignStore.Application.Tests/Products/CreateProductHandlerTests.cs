using Moq;
using MockQueryable.Moq;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Application.Products.Commands.CreateProduct;
using SovereignStore.Domain.Entities;
using SovereignStore.Application.Products.Commands;
using SovereignStore.Application.Common;


namespace SovereignStore.Application.Tests.Products;

public class CreateProductHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();

        var productsDbSetMock = new List<Product>().BuildMockDbSet();
        _contextMock.Setup(c => c.Products).Returns(productsDbSetMock.Object);

        _handler = new CreateProductHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WithoutCategoryId_ShouldAddProductAndSaveChanges()
    {
        // Arrange
        var command = new CreateProductCommand("Wireless Mouse", 49.99m, 20, null);

        // Act
        var productId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, productId);
        _contextMock.Verify(
            c => c.Products.AddAsync(
                It.Is<Product>(p =>
                   p.Id == productId &&
                   p.Name == "Wireless Mouse" &&
                   p.Price == 49.99m &&
                   p.Stock == 20 &&
                   p.CategoryId == null),
                It.IsAny<CancellationToken>()),
            Times.Once());
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

    }

    [Fact]
    public async Task Handle_WhenCategoryExists_ShouldAssignCategoryAndCreateProduct()
    {
        // Arrange
        var category = new Category("Electronics");
        var categoriesDbSetMock = new List<Category> { category }.BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);

        var command = new CreateProductCommand("Mechanical Keyboard", 129.99m, 15, category.Id);

        // Act
        var productId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, productId);
        _contextMock.Verify(
            c => c.Products.AddAsync(
            It.Is<Product>(p =>
                p.Id == productId &&
                p.Name == "Mechanical Keyboard" &&
                p.Price == 129.99m &&
                p.Stock == 15 &&
                p.CategoryId == category.Id
                ),
            It.IsAny<CancellationToken>()),
        Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCategoryDoesNotExist_ShouldThrowNotFoundException() 
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var emptyCategoriesDbSetMock = new List<Category>().BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(emptyCategoriesDbSetMock.Object);

        var command = new CreateProductCommand("USB-C Hub", 39.99m, 10, missingCategoryId);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
              _handler.Handle(command, CancellationToken.None));

        _contextMock.Verify(
              c => c.Products.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
              Times.Never);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
