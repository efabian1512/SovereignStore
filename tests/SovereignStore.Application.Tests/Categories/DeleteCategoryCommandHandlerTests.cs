using MockQueryable.Moq;
using Moq;
using SovereignStore.Application.Categories.Commands;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Tests.Categories;

public class DeleteCategoryCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly DeleteCategoryCommandHandler _handler;

    public DeleteCategoryCommandHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();
        _handler = new DeleteCategoryCommandHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoryDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var categoriesDbSetMock = new List<Category>().BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);

        var command = new DeleteCategoryCommand(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result);
        categoriesDbSetMock.Verify(d => d.Remove(It.IsAny<Category>()), Times.Never);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCategoryHasProducts_ShouldThrowConflictException()
    {
        // Arrange
        var category = new Category("Plants", "Ornamental Plants");
        var product = new Product("Coconut", 10, 80);
        product.AssignCategory(category.Id);

        var categoriesDbSetMock = new List<Category> { category }.BuildMockDbSet();
        categoriesDbSetMock
            .Setup(d => d.FindAsync(
                It.Is<object[]>(ids => ids.Length > 0 && (Guid)ids[0] == category.Id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        var productsDbSetMock = new List<Product> { product }.BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);
        _contextMock.Setup(c => c.Products).Returns(productsDbSetMock.Object);

        var command = new DeleteCategoryCommand(category.Id);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(command, CancellationToken.None));

        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCategoryHasNoProducts_ShouldRemoveCategoryAndReturnTrue()
    {
        // Arrange
        var category = new Category("Books", "Personal Growth Books");

        var categoriesDbSetMock = new List<Category> { category }.BuildMockDbSet();

        var productsDbSetMock = new List<Product>().BuildMockDbSet();
        categoriesDbSetMock
            .Setup(d => d.FindAsync(
                It.Is<object[]>(ids => ids.Length > 0 && (Guid)ids[0] == category.Id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);
        _contextMock.Setup(c => c.Products).Returns(productsDbSetMock.Object);

        var command = new DeleteCategoryCommand(category.Id);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        categoriesDbSetMock.Verify(d => d.Remove(category), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
