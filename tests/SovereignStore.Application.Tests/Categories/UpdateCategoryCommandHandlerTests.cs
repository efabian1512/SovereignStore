using Microsoft.EntityFrameworkCore;
using Moq;
using SovereignStore.Application.Categories.Commands;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Tests.Categories;

public class UpdateCategoryCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly Mock<DbSet<Category>> _categoriesDbSetMock;
    private readonly UpdateCategoryCommandHandler _handler;

    public UpdateCategoryCommandHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();
        _categoriesDbSetMock = new Mock<DbSet<Category>>();

        _contextMock.Setup(c => c.Categories).Returns(_categoriesDbSetMock.Object);

      
        
        _handler = new UpdateCategoryCommandHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoryExists_ShouldUpdateCategoryAndSaveChanges()
    {
        // Arrange
        var category = new Category("Old Name", "Old Description");
        var command = new UpdateCategoryCommand(category.Id, "New Name", "New Description");

        _categoriesDbSetMock
            .Setup(d => d.FindAsync(new object[] { category.Id }, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("New Name", category.Name);
        Assert.Equal("New Description", category.Description);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCategoryDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        var command = new UpdateCategoryCommand(missingId, "New Name", "New DEscription");

        _categoriesDbSetMock
            .Setup(d => d.FindAsync(new object[] { missingId }, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
              _handler.Handle(command, CancellationToken.None));

        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
