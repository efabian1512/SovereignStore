using FluentValidation.TestHelper;
using SovereignStore.Application.Categories.Commands;

namespace SovereignStore.Application.Tests.Categories;

public class CreateCategoryCommandValidatorTests
{
    private readonly CreateCategoryCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new CreateCategoryCommand("Electronics", "Devices and gadgets");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenDescriptionIsNull_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new CreateCategoryCommand("Electronics", null);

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
        var command = new CreateCategoryCommand(invalidName, "Valid description");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Category name is required.");
    }

    [Fact]
    public void Validate_WhenNameExceedsMaxLength_ShouldHaveValidationError()
    {
        // Arrange
        var longName = new string('a', 101);
        var command = new CreateCategoryCommand(longName, "Valid description");

        // Act
        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Category name must not exceed 100 characters.");
    }

    [Fact]
    public void Validate_WhenDEscriptionExceedsMaxLength_ShouldHaveValidationError()
    {
        // Arrange
        var longDescription = new string('a', 501);
        var command = new CreateCategoryCommand("Electronics", longDescription);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Description)
            .WithErrorMessage("Description must not exceed 500 characters");
    }
}
