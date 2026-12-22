using FluentValidation.TestHelper;
using SovereignStore.Application.Categories.Commands;

namespace SovereignStore.Application.Categories;

public class UpdateCategoryCommandValidatorTests
{
    private readonly UpdateCategoryCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenComandIsValid_ShouldNotHaveValidationErrors()
    {

        // Arrange
        var command = new UpdateCategoryCommand(Guid.NewGuid(), "Electronics", "Updated description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();

    }

    [Fact]
    public void Validate_WhenDescriptionIsNull_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new UpdateCategoryCommand(Guid.NewGuid(), "Electronics", null);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WhenNameIsEmpty_ShouldHaveValidationError(string invalidName)
    {
        // Arrange
        var command = new UpdateCategoryCommand(Guid.NewGuid(), invalidName, "Valid description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Name is required.");
    }

    [Fact]
    public void Validate_WhenDescriptionExceedsMaxLength_ShouldHaveValidationError()
    {
        // Arrange
        var longDescption = new string('a', 501);
        var command = new UpdateCategoryCommand(Guid.NewGuid(), "Electronics", longDescption);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Description)
            .WithErrorMessage("Description must not exceed 500 characters");
    }

    [Fact]
    public void Validate_WhenNameExceedsMaxLength_ShouldHaveValidationError()
    {
        // Arrange
        var longName = new string('a', 101);
        var command = new UpdateCategoryCommand(Guid.NewGuid(), longName, "Valid description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Name must not exceed 100 characters.");
    }
}
