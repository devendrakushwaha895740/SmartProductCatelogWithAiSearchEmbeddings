using System.ComponentModel.DataAnnotations;
using SmartProductCatalog.Entities;

namespace SmartProductCatalog.Models;

public class ProductInputModel
{
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(1000)] public string Description { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Category { get; set; } = string.Empty;
    [Range(0.01, 100000)] public decimal Price { get; set; }
    [Url, StringLength(500)] public string ImageUrl { get; set; } = string.Empty;

    public Product ToEntity() => new() { Name = Name, Description = Description, Category = Category, Price = Price, ImageUrl = ImageUrl };
    public void ApplyTo(Product product) { product.Name = Name; product.Description = Description; product.Category = Category; product.Price = Price; product.ImageUrl = ImageUrl; }
    public static ProductInputModel From(Product p) => new() { Name = p.Name, Description = p.Description, Category = p.Category, Price = p.Price, ImageUrl = p.ImageUrl };
}

public record ProductListViewModel(IReadOnlyList<Product> Products, IReadOnlyList<string> Categories, string? Category, int Page, int PageSize, int TotalCount)
{
    public int PageCount => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record ProductSearchResult(Product Product, double Similarity);
