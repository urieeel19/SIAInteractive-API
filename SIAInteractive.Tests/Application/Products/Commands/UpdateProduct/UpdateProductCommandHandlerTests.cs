using FluentAssertions;
using Moq;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.Commands.UpdateProduct;
using SIAInteractive.Application.Products.Repositories;
using SIAInteractive.Domain.Entities;

namespace SIAInteractive.Tests.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly UpdateProductCommandHandler _handler;

        public UpdateProductCommandHandlerTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _handler = new UpdateProductCommandHandler(_productRepositoryMock.Object, _categoryRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_Return_Failure_When_Product_Not_Found()
        {
            // Arrange
            var command = new UpdateProductCommand(
                ProductId: 999,
                Name: "Producto Inexistente",
                Description: "Desc",
                Image: "img.jpg",
                CategoryIds: new[] { 1 });

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors.Should().Contain("Producto no encontrado");
            result.ErrorCode.Should().Be(ResultErrorCode.BadRequest);

            _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Handle_Should_Return_Failure_When_Name_Is_Invalid(string invalidName)
        {
            // Arrange
            var existingProduct = new Product { ProductID = 1 };
            var command = new UpdateProductCommand(
                ProductId: 1,
                Name: invalidName,
                Description: "Desc",
                Image: "img.jpg",
                CategoryIds: new[] { 1 });

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(existingProduct.ProductID, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingProduct);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors.Should().Contain("El nombre del producto es obligatorio");
            result.ErrorCode.Should().Be(ResultErrorCode.BadRequest);
        }

        [Fact]
        public async Task Handle_Should_Return_Failure_When_Categories_Do_Not_Exist()
        {
            // Arrange
            var existingProduct = new Product
            {
                ProductID = 10,
                ProductCategories = new List<ProductCategory>()
            };

            var command = new UpdateProductCommand(
                ProductId: 10,
                Name: "Producto Nuevo",
                Description: "Desc",
                Image: "img.jpg",
                CategoryIds: new[] { 1, 2, 3 });

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(existingProduct.ProductID, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingProduct);

            _categoryRepositoryMock
                .Setup(r => r.GetByIdsAsync(command.CategoryIds, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Category> { new Category { CategoryID = 1, Name = "Cat1" } }); // faltan 2

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors.Should().Contain("Una o más categorías no existen");
            result.ErrorCode.Should().Be(ResultErrorCode.BadRequest);

            _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Update_Product_And_Return_Success()
        {
            // Arrange
            var existingProduct = new Product
            {
                ProductID = 10,
                Name = "Viejo nombre",
                Description = "Vieja desc",
                Image = "vieja.jpg",
                ProductCategories = new List<ProductCategory>
                {
                    new ProductCategory { CategoryID = 1 },
                    new ProductCategory { CategoryID = 2 }
                }
            };

            var command = new UpdateProductCommand(
                ProductId: 10,
                Name: "Nuevo nombre",
                Description: "Nueva desc",
                Image: "nueva.jpg",
                CategoryIds: new[] { 3, 4 });

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingProduct);

            _categoryRepositoryMock
                .Setup(r => r.GetByIdsAsync(command.CategoryIds, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Category>
                {
                    new Category { CategoryID = 3, Name = "Cat3" },
                    new Category { CategoryID = 4, Name = "Cat4" }
                });

            _productRepositoryMock
                .Setup(r => r.UpdateAsync(existingProduct, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.Name.Should().Be("Nuevo nombre");
            result.Data.Description.Should().Be("Nueva desc");
            result.Data.Image.Should().Be("nueva.jpg");
            result.Data.Categories.Should().HaveCount(2);
            result.Data.Categories.Should().Contain(c => c.Name == "Cat3");
            result.Data.Categories.Should().Contain(c => c.Name == "Cat4");

            _productRepositoryMock.Verify(r => r.UpdateAsync(existingProduct, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Pass_CancellationToken_To_Repositories()
        {
            // Arrange
            var existingProduct = new Product
            {
                ProductID = 40,
                ProductCategories = new List<ProductCategory>()
            };

            var command = new UpdateProductCommand(
                ProductId: 40,
                Name: "Producto Token",
                Description: "Desc",
                Image: "img.jpg",
                CategoryIds: new[] { 1 });

            var cancellationToken = new CancellationToken();

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(40, cancellationToken))
                .ReturnsAsync(existingProduct);

            _categoryRepositoryMock
                .Setup(r => r.GetByIdsAsync(command.CategoryIds, cancellationToken))
                .ReturnsAsync(new List<Category> { new Category { CategoryID = 1, Name = "Cat1" } });

            _productRepositoryMock
                .Setup(r => r.UpdateAsync(existingProduct, cancellationToken))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, cancellationToken);

            // Assert
            result.IsSuccess.Should().BeTrue();

            _productRepositoryMock.Verify(r => r.UpdateAsync(existingProduct, cancellationToken), Times.Once);
            _categoryRepositoryMock.Verify(r => r.GetByIdsAsync(command.CategoryIds, cancellationToken), Times.Once);
        }
    }
}
