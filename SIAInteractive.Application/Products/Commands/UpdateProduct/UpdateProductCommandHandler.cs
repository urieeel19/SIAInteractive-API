using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.DTOs;
using SIAInteractive.Application.Products.Repositories;
using SIAInteractive.Domain.Entities;

namespace SIAInteractive.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public UpdateProductCommandHandler(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<ProductResponse>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            // Validar que el producto exista
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
            if (product is null)
                return Result<ProductResponse>.Failure("Producto no encontrado", ResultErrorCode.BadRequest);

            // Validar que el nombre sea válido
            if (string.IsNullOrWhiteSpace(request.Name))
                return Result<ProductResponse>.Failure("El nombre del producto es obligatorio", ResultErrorCode.BadRequest);

            // Validar existencia de categorías
            var categories = await _categoryRepository.GetByIdsAsync(request.CategoryIds, cancellationToken);
            if (categories.Count != request.CategoryIds.Length)
                return Result<ProductResponse>.Failure("Una o más categorías no existen", ResultErrorCode.BadRequest);

            // Actualizar propiedades principales
            product.Name = request.Name;
            product.Description = request.Description;
            product.Image = request.Image;

            // Actualizar las categorías asociadas
            product.ProductCategories.Clear();
            foreach (var categoryId in request.CategoryIds)
            {
                product.ProductCategories.Add(new ProductCategory
                {
                    ProductID = product.ProductID,
                    CategoryID = categoryId
                });
            }

            // Guardar cambios
            await _productRepository.UpdateAsync(product, cancellationToken);

            // Mapear respuesta
            var responseCategories = categories
                .Select(cat => new CategoryResponse(cat.CategoryID, cat.Name))
                .ToList();

            var response = new ProductResponse(
                product.ProductID,
                product.Name,
                product.Description,
                product.Image,
                responseCategories
            );

            return Result<ProductResponse>.Success(response);
        }
    }
}
