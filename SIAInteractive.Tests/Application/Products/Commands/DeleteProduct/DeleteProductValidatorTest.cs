using FluentValidation.TestHelper;
using SIAInteractive.Application.Products.Commands.DeleteProduct;

namespace SIAInteractive.Tests.Application.Products.Commands.DeleteProduct
{
    public class DeleteProductValidatorTests
    {
        private readonly DeleteProductValidator _validator;

        public DeleteProductValidatorTests()
        {
            _validator = new DeleteProductValidator();
        }

        [Fact]
        public void Should_Have_Error_When_ProductId_Is_Zero()
        {
            // Arrange
            var command = new DeleteProductCommand(0);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ProductId)
                .WithErrorMessage("Debe indicar un Id de producto válido para eliminar.");
        }

        [Fact]
        public void Should_Have_Error_When_ProductId_Is_Negative()
        {
            // Arrange
            var command = new DeleteProductCommand(-5);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ProductId)
                .WithErrorMessage("Debe indicar un Id de producto válido para eliminar.");
        }

        [Fact]
        public void Should_Not_Have_Error_When_ProductId_Is_Positive()
        {
            // Arrange
            var command = new DeleteProductCommand(10);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.ProductId);
        }
    }
}
