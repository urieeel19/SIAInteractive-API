using FluentAssertions;
using MediatR;
using Moq;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.Commands.DeleteProduct;
using SIAInteractive.Application.Products.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Tests.Application.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly DeleteProductCommandHandler _handler;

        public DeleteProductCommandHandlerTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _handler = new DeleteProductCommandHandler(_productRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnFailure_WhenProductNotFound()
        {
            // Arrange
            var command = new DeleteProductCommand(123);
            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Product?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors.Should().ContainSingle("Producto no encontrado");
            result.ErrorCode.Should().Be(ResultErrorCode.NotFound);
            _productRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_DeleteProduct_WhenProductExists()
        {
            // Arrange
            var command = new DeleteProductCommand (1);
            var product = new Domain.Entities.Product { ProductID = 1 };

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            _productRepositoryMock
                .Setup(r => r.DeleteAsync(product.ProductID, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().Be(Unit.Value);
            _productRepositoryMock.Verify(r => r.DeleteAsync(product.ProductID, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ReturnFailure_WhenRepositoryThrowsException()
        {
            // Arrange
            var command = new DeleteProductCommand (10);
            var product = new Domain.Entities.Product { ProductID = 10 };

            _productRepositoryMock
                .Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            _productRepositoryMock
                .Setup(r => r.DeleteAsync(product.ProductID, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("DB error"));

            // Act & Assert
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<System.Exception>()
                .WithMessage("DB error");
        }
    }
}
