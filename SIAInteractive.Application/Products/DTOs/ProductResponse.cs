namespace SIAInteractive.Application.Products.DTOs
{
    public record ProductResponse(
        int ProductId,
        string Name,
        string? Description,
        string? Image,
        List<CategoryResponse> Categories
    );
    public record CategoryResponse(
    int Id,
    string Name);
}
