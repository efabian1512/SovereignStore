
using FluentValidation.TestHelper;
using SovereignStore.Application.Products.Commands;
using SovereignStore.Application.Products.Commands.CreateProduct;

namespace SovereignStore.Application.Tests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldHaveNoError()
    {
        // Arrange
        var command = new CreateProductCommand("Mechanical Keyboard", 129.99m, 15, Guid.NewGuid());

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
        var command = new CreateProductCommand(invalidName, 50m, 10);

        // Act 
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Product name is required");
    }

    [Fact]
    public void Validate_WhenNameExceeds100Characters_ShouldHaveValidationError()
    {
        // Arrange
        var longName = new string('A', 101);
        var command = new CreateProductCommand(longName, 50m, 10);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name)
            .WithErrorMessage("Product name must not exceed 100 characters.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10.50)]
    public void Validate_WhenPriceIsZeroOrNegative_ShouldHaveValidationError(decimal invalidPrice)
    {
        // Arrange
        var command = new CreateProductCommand("Mouse", invalidPrice, 10);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Price)
            .WithErrorMessage("Price must be greater than zero.");
    }

    [Fact]
    public void Validate_WhenStockIsNegative_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand("Mouse", 25m, -1);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Stock)
            .WithErrorMessage("Stock cannot be negative.");
    }

    [Fact]
    public void Validate_WhenCategoryIdISEmptyGuid_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand("Mouse", 25m, 5, Guid.Empty);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.CategoryId)
            .WithErrorMessage("CategoryId cannot be an empty GUID.");
    }

    [Fact]
    public void Validate_WhenCategoryIdIsNull_ShouldHaveNoErrors()
    {
        // Arrange
        var command = new CreateProductCommand("Mouse", 25m, 5, null);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
