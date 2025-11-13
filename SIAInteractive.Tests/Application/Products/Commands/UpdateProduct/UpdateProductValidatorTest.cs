using FluentValidation.TestHelper;
using SIAInteractive.Application.Products.Commands.UpdateProduct;

namespace SIAInteractive.Tests.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductValidatorTests
    {
        private readonly UpdateProductValidator _validator;

        public UpdateProductValidatorTests()
        {
            _validator = new UpdateProductValidator();
        }

        // --- ProductId ---
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_ProductId_Is_Invalid(int invalidId)
        {
            var command = new UpdateProductCommand(
                ProductId: invalidId,
                Name: "Nombre válido",
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.ProductId)
                  .WithErrorMessage("Debe indicar un Id de producto válido");
        }

        [Fact]
        public void Should_Not_Have_Error_When_ProductId_Is_Valid()
        {
            var command = new UpdateProductCommand(
                ProductId: 5,
                Name: "Nombre válido",
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveValidationErrorFor(x => x.ProductId);
        }

        // --- Name ---
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Should_Have_Error_When_Name_Is_Empty(string invalidName)
        {
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: invalidName,
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre es obligatorio");
        }

        [Fact]
        public void Should_Have_Error_When_Name_Exceeds_Max_Length()
        {
            var longName = new string('a', 101);
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: longName,
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre no puede superar los 100 caracteres");
        }

        // --- Description ---
        [Fact]
        public void Should_Have_Error_When_Description_Exceeds_Max_Length()
        {
            var longDescription = new string('a', 501);
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: "Nombre válido",
                Description: longDescription,
                Image: "imagen.jpg",
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Description)
                  .WithErrorMessage("La descripción no puede superar los 500 caracteres");
        }

        // --- Image ---
        [Fact]
        public void Should_Have_Error_When_Image_Exceeds_Max_Length()
        {
            var longImage = new string('a', 201);
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: "Nombre válido",
                Description: "Descripción válida",
                Image: longImage,
                CategoryIds: new[] { 1 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Image)
                  .WithErrorMessage("El nombre de la imagen no puede superar los 200 caracteres");
        }

        // --- CategoryIds ---
        [Fact]
        public void Should_Have_Error_When_CategoryIds_Is_Empty()
        {
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: "Nombre válido",
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new int[0]);

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.CategoryIds)
                  .WithErrorMessage("Debe indicar al menos una categoría válida");
        }

        [Fact]
        public void Should_Have_Error_When_Any_CategoryId_Is_Non_Positive()
        {
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: "Nombre válido",
                Description: "Descripción válida",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1, 0, -3 });

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.CategoryIds)
                  .WithErrorMessage("Todos los IDs de categoría deben ser mayores a 0");
        }

        [Fact]
        public void Should_Not_Have_Error_When_All_Fields_Are_Valid()
        {
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: "Producto válido",
                Description: "Descripción corta",
                Image: "imagen.jpg",
                CategoryIds: new[] { 1, 2 });

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
