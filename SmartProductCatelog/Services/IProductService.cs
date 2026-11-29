using SmartProductCatalog.Entities;
using SmartProductCatalog.Models;

namespace SmartProductCatalog.Services;

public interface IProductService
{
    Task<ProductListViewModel> GetPagedAsync(string? category, int page, int pageSize);
    Task<Product> GetRequiredAsync(int id);
    Task CreateAsync(ProductInputModel model);
    Task UpdateAsync(int id, ProductInputModel model);
    Task DeleteAsync(int id);
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task GenerateEmbeddingsAsync();
}
