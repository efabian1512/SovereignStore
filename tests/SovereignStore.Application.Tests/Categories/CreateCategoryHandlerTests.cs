

using Microsoft.EntityFrameworkCore;
using Moq;
using SovereignStore.Application.Categories.Commands;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Tests.Categories;

public class CreateCategoryHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly Mock<DbSet<Category>> _categoriesDbSetMock;
    private readonly CreateCategoryHandler _handler;

    public CreateCategoryHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();
        _categoriesDbSetMock = new Mock<DbSet<Category>>();

        _contextMock.Setup(c => c.Categories).Returns(_categoriesDbSetMock.Object);

        _handler = new CreateCategoryHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldAddCategoryAndSaveChanges()
    {
        // Arrange
        var command = new CreateCategoryCommand("Electronics", "Devices and gadgets");
        Category? addedCategory = null;

        _categoriesDbSetMock
            .Setup(d => d.Add(It.IsAny<Category>()))
            .Callback<Category>(c => addedCategory = c);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var resultId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, resultId);
        Assert.NotNull(addedCategory);
        Assert.Equal(resultId, addedCategory!.Id);
        Assert.Equal("Electronics", addedCategory.Name);
        Assert.Equal("Devices and gadgets", addedCategory.Description);

        _categoriesDbSetMock.Verify(d => d.Add(It.IsAny<Category>()), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),Times.Once);

    }
}
