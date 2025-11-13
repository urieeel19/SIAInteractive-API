using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Tests.Application.Products.Commands.CreateProduct
{
    using FluentValidation.TestHelper;
    using global::SIAInteractive.Application.Products.Commands.CreateProduct;
    using Xunit;

    namespace SIAInteractive.Tests.Application.Products.Commands.CreateProduct
    {
        public class CreateProductCommandValidatorTests
        {
            private readonly CreateProductCommandValidator _validator;

            public CreateProductCommandValidatorTests()
            {
                _validator = new CreateProductCommandValidator();
            }

            [Fact]
            public void Should_Have_Error_When_Name_Is_Empty()
            {
                var command = new CreateProductCommand("", "desc", "img.jpg", new[] { 1 });
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Name)
                    .WithErrorMessage("El nombre es obligatorio");
            }

            [Fact]
            public void Should_Have_Error_When_Name_Exceeds_Max_Length()
            {
                var longName = new string('A', 101);
                var command = new CreateProductCommand(longName, "desc", "img.jpg", new[] { 1 });
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Name)
                    .WithErrorMessage("El nombre no puede superar los 100 caracteres");
            }

            [Fact]
            public void Should_Not_Have_Error_When_Name_Is_Valid()
            {
                var command = new CreateProductCommand("Producto válido", "desc", "img.jpg", new[] { 1 });
                var result = _validator.TestValidate(command);
                result.ShouldNotHaveValidationErrorFor(x => x.Name);
            }

            [Fact]
            public void Should_Have_Error_When_Description_Too_Long()
            {
                var longDesc = new string('B', 501);
                var command = new CreateProductCommand("Nombre", longDesc, "img.jpg", new[] { 1 });
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Description)
                    .WithErrorMessage("La descripción no puede superar los 500 caracteres");
            }

            [Fact]
            public void Should_Have_Error_When_Image_Too_Long()
            {
                var longImg = new string('C', 201);
                var command = new CreateProductCommand("Nombre", "desc", longImg, new[] { 1 });
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Image)
                    .WithErrorMessage("El nombre de la imagen no puede superar los 200 caracteres");
            }

            [Fact]
            public void Should_Have_Error_When_CategoryIds_Empty()
            {
                var command = new CreateProductCommand("Nombre", "desc", "img.jpg", Array.Empty<int>());
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.CategoryIds)
                    .WithErrorMessage("Debe indicar al menos una categoría válida");
            }

            [Fact]
            public void Should_Have_Error_When_CategoryIds_Contain_Invalid_Value()
            {
                var command = new CreateProductCommand("Nombre", "desc", "img.jpg", new[] { 0, -1 });
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor("CategoryIds[0]")
                    .WithErrorMessage("El Id de categoría debe ser mayor a 0");
            }

            [Fact]
            public void Should_Not_Have_Errors_When_All_Fields_Are_Valid()
            {
                var command = new CreateProductCommand(
                    "Nombre válido",
                    "Descripción corta",
                    "imagen.jpg",
                    new[] { 1, 2 }
                );

                var result = _validator.TestValidate(command);

                result.ShouldNotHaveAnyValidationErrors();
            }
        }
    }

}
