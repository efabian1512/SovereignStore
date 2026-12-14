using MockQueryable.Moq;
using Moq;
using SovereignStore.Application.Categories.Queries;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Tests.Categories;

public class GetCategoriesHandlerTests
{
    private readonly Mock<IAppDbContext> _contextMock;
    private readonly GetCategoriesHandler _handler;

    public GetCategoriesHandlerTests()
    {
        _contextMock = new Mock<IAppDbContext>();
        _handler = new GetCategoriesHandler(_contextMock.Object);

    }

    [Fact]
    public async Task Handle_WhenCategoriesExist_ShouldReturnCategoryDtos()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category("Electronics", "Devices and gadgets"),
            new Category("Books")
        };

        var categoriesDbSetMock = categories.BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(categoriesDbSetMock.Object);

        var query = new GetCategoriesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].Name);
        Assert.Equal("Devices and gadgets", result[0].Description);
        Assert.Null(result[1].Description);
    }

    [Fact]
    public async Task Handle_WhenNoCategoriesExist_ShouldReturnEmptyList()
    {
        // Arrange
        var emptyCategoriesDbSetMock = new List<Category>().BuildMockDbSet();
        _contextMock.Setup(c => c.Categories).Returns(emptyCategoriesDbSetMock.Object);

        var query = new GetCategoriesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }
}
