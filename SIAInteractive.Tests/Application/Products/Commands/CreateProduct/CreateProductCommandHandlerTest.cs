namespace SIAInteractive.Tests.Application.Products.Commands.CreateProduct
{
    using FluentAssertions;
    using global::SIAInteractive.Application.Common.Enums;
    using global::SIAInteractive.Application.Products.Commands.CreateProduct;
    using global::SIAInteractive.Application.Products.Repositories;
    using global::SIAInteractive.Domain.Entities;
    using Moq;
    using Xunit;

    namespace SIAInteractive.Tests.Application.Products.Commands.CreateProduct
    {
        public class CreateProductCommandHandlerTests
        {
            private readonly Mock<IProductRepository> _productRepositoryMock;
            private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
            private readonly CreateProductCommandHandler _handler;

            public CreateProductCommandHandlerTests()
            {
                _productRepositoryMock = new Mock<IProductRepository>();
                _categoryRepositoryMock = new Mock<ICategoryRepository>();
                _handler = new CreateProductCommandHandler(_productRepositoryMock.Object, _categoryRepositoryMock.Object);
            }

            [Fact]
            public async Task Handle_Should_Return_Failure_When_Name_Is_Empty()
            {
                // Arrange
                var command = new CreateProductCommand(
                    Name: " ",
                    Description: "desc",
                    Image: "img.jpg",
                    CategoryIds: new[] { 1 });

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                result.IsSuccess.Should().BeFalse();
                result.ErrorCode.Should().Be(ResultErrorCode.BadRequest);
                result.Errors.Should().Contain("El nombre del producto es obligatorio");

                _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
            }

            [Fact]
            public async Task Handle_Should_Return_Failure_When_Category_Does_Not_Exist()
            {
                // Arrange
                var command = new CreateProductCommand(
                    Name: "Producto",
                    Description: "desc",
                    Image: "img.jpg",
                    CategoryIds: new[] { 1, 2 });

                _categoryRepositoryMock
                    .Setup(x => x.GetByIdsAsync(It.IsAny<int[]>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new List<Category> { new Category { CategoryID = 1, Name = "Cat1" } });

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                result.IsSuccess.Should().BeFalse();
                result.ErrorCode.Should().Be(ResultErrorCode.BadRequest);
                result.Errors.Should().Contain("Una o más categorías no existen");

                _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
            }

            [Fact]
            public async Task Handle_Should_Create_Product_When_Valid()
            {
                // Arrange
                var command = new CreateProductCommand(
                    Name: "Nuevo Producto",
                    Description: "Descripción",
                    Image: "imagen.jpg",
                    CategoryIds: new[] { 1, 2 });

                var categories = new List<Category>
            {
                new Category { CategoryID = 1, Name = "Cat1" },
                new Category { CategoryID = 2, Name = "Cat2" }
            };

                _categoryRepositoryMock
                    .Setup(x => x.GetByIdsAsync(command.CategoryIds, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(categories);

                var createdProduct = new Product
                {
                    ProductID = 10,
                    Name = command.Name,
                    Description = command.Description,
                    Image = command.Image,
                    ProductCategories = command.CategoryIds.Select(id => new ProductCategory { CategoryID = id }).ToList()
                };

                _productRepositoryMock
                    .Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(createdProduct);

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                result.IsSuccess.Should().BeTrue();
                result.Data.Should().NotBeNull();
                result.Data.ProductId.Should().Be(10);
                result.Data.Name.Should().Be(command.Name);
                result.Data.Categories.Should().HaveCount(2);
                result.Data.Categories.Should().Contain(c => c.Id == 1 && c.Name == "Cat1");
                result.Data.Categories.Should().Contain(c => c.Id == 2 && c.Name == "Cat2");

                _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
            }

            [Fact]
            public async Task Handle_Should_Pass_CancellationToken_To_Repositories()
            {
                // Arrange
                var cancellationToken = new CancellationToken();
                var command = new CreateProductCommand(
                    Name: "Producto Token",
                    Description: "desc",
                    Image: "img.jpg",
                    CategoryIds: new[] { 5 });

                var categories = new List<Category> { new Category { CategoryID = 5, Name = "Cat5" } };

                _categoryRepositoryMock
                    .Setup(x => x.GetByIdsAsync(command.CategoryIds, cancellationToken))
                    .ReturnsAsync(categories);

                _productRepositoryMock
                    .Setup(x => x.AddAsync(It.IsAny<Product>(), cancellationToken))
                    .ReturnsAsync(new Product { ProductID = 5 });

                // Act
                var result = await _handler.Handle(command, cancellationToken);

                // Assert
                result.IsSuccess.Should().BeTrue();

                _categoryRepositoryMock.Verify(x => x.GetByIdsAsync(command.CategoryIds, cancellationToken), Times.Once);
                _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>(), cancellationToken), Times.Once);
            }

            [Fact]
            public async Task Handle_Should_Allow_Empty_Description()
            {
                // Arrange
                var command = new CreateProductCommand(
                    Name: "Producto Sin Descripción",
                    Description: "",
                    Image: "imagen.jpg",
                    CategoryIds: new[] { 1 });

                var categories = new List<Category> { new Category { CategoryID = 1, Name = "Cat" } };

                _categoryRepositoryMock
                    .Setup(x => x.GetByIdsAsync(command.CategoryIds, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(categories);

                _productRepositoryMock
                    .Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new Product { ProductID = 11, Name = command.Name, Description = "", Image = command.Image });

                // Act
                var result = await _handler.Handle(command, CancellationToken.None);

                // Assert
                result.IsSuccess.Should().BeTrue();
                result.Data.Should().NotBeNull();
                result.Data.Description.Should().BeEmpty();
            }
        }
    }
}
