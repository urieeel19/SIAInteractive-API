using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.DTOs;
using SIAInteractive.Application.Products.Repositories;
using SIAInteractive.Domain.Entities;

namespace SIAInteractive.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public CreateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<ProductResponse>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Result<ProductResponse>.Failure("El nombre del producto es obligatorio", ResultErrorCode.BadRequest);

            var categories = await _categoryRepository.GetByIdsAsync(request.CategoryIds, cancellationToken);
            if (categories.Count != request.CategoryIds.Length)
                return Result<ProductResponse>.Failure("Una o más categorías no existen", ResultErrorCode.BadRequest);

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Image = request.Image,
                ProductCategories = [.. request.CategoryIds.Select(categoryId => new ProductCategory { CategoryID = categoryId })]
            };

            var createdProduct = await _productRepository.AddAsync(product, cancellationToken);

            var responseCategories = categories
                .Select(cat => new CategoryResponse(cat.CategoryID, cat.Name))
                .ToList();

            var response = new ProductResponse(
                createdProduct.ProductID,
                createdProduct.Name,
                createdProduct.Description,
                createdProduct.Image,
                responseCategories
            );

            return Result<ProductResponse>.Success(response);
        }

    }
}
