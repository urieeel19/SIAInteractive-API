using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Products.DTOs;
using SIAInteractive.Application.Products.Queries.GetProducts;
using SIAInteractive.Application.Products.Repositories;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<List<ProductResponse>>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<List<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);

        var responses = products.Select(product =>
        {
            var categories = product.ProductCategories
                .Select(pc => new CategoryResponse(pc.CategoryID, pc.Category?.Name ?? string.Empty))
                .ToList();

            return new ProductResponse(
                product.ProductID,
                product.Name,
                product.Description,
                product.Image,
                categories
            );
        }).ToList();

            return Result<List<ProductResponse>>.Success(responses);
    }
}
