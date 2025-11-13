using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Products.DTOs;
using SIAInteractive.Application.Products.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
            if (product is null)
                return Result<ProductResponse>.Failure("Producto no encontrado");

            var categories = product.ProductCategories
                .Select(pc => new CategoryResponse(pc.CategoryID, pc.Category?.Name ?? string.Empty))
                .ToList();

            var response = new ProductResponse(
                product.ProductID,
                product.Name,
                product.Description,
                product.Image,
                categories
            );

            return Result<ProductResponse>.Success(response);
        }
    }
}
