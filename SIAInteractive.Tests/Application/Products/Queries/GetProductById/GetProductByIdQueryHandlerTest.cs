using FluentAssertions;
using Moq;
using SIAInteractive.Application.Products.Queries.GetProductById;
using SIAInteractive.Application.Products.Repositories;
using SIAInteractive.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Tests.Application.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly GetProductByIdQueryHandler _handler;

        public GetProductByIdQueryHandlerTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _handler = new GetProductByIdQueryHandler(_productRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenProductNotFound()
        {
            // Arrange
            var query = new GetProductByIdQuery(ProductId: 99);
            _productRepositoryMock
                .Setup(repo => repo.GetByIdAsync(query.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors.Should().ContainSingle("Producto no encontrado");
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WithMappedCategories()
        {
            // Arrange
            var query = new GetProductByIdQuery(ProductId: 1);

            var category = new Category { CategoryID = 10, Name = "Electrónica" };
            var product = new Product
            {
                ProductID = 1,
                Name = "Celular",
                Description = "Un smartphone moderno",
                Image = "celular.jpg",
                ProductCategories = new List<ProductCategory>
                {
                    new ProductCategory
                    {
                        ProductID = 1,
                        CategoryID = 10,
                        Category = category
                    }
                }
            };

            _productRepositoryMock
                .Setup(repo => repo.GetByIdAsync(query.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Errors.Should().BeEmpty();

            result.Data.Should().NotBeNull();
            result.Data!.ProductId.Should().Be(1);
            result.Data.Name.Should().Be("Celular");
            result.Data.Description.Should().Be("Un smartphone moderno");
            result.Data.Image.Should().Be("celular.jpg");

            result.Data.Categories.Should().HaveCount(1);
            var categoryResponse = result.Data.Categories.First();
            categoryResponse.Id.Should().Be(10);
            categoryResponse.Name.Should().Be("Electrónica");
        }
    }
}
