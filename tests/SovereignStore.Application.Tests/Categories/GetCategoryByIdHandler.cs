
using MockQueryable.Moq;
using Moq;
using SovereignStore.Application.Categories.Queries;
using SovereignStore.Application.Common;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Tests.Categories;

public class GetCategoryByIdHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly GetCategoryByIdHandler _handler;

    public GetCategoryByIdHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();
        _handler = new GetCategoryByIdHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoryExists_ShouldReturnCategoryDto()
    {
        // Arrange
        var category = new Category("Electronics", "Devices and gadgets");
        var categoriesDbSetMock = new List<Category> { category }.BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);

        var query = new GetCategoryByIdQuery(category.Id);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(category.Id, result.Id);
        Assert.Equal("Electronics", result.Name);
        Assert.Equal("Devices and gadgets", result.Description);
    }

    [Fact]
    public async Task Handle_WhenCategoryDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var emptyCategoryDbSetMock = new List<Category>().BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(emptyCategoryDbSetMock.Object);

        var query = new GetCategoryByIdQuery(missingCategoryId);

        // Acct & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(query, CancellationToken.None));
    }

}
