using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<Unit>>
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<Unit>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
            if (product is null)
                return Result<Unit>.Failure("Producto no encontrado", ResultErrorCode.NotFound);

            await _productRepository.DeleteAsync(product.ProductID, cancellationToken);

            return Result<Unit>.Success(Unit.Value);
        }
    }
}
