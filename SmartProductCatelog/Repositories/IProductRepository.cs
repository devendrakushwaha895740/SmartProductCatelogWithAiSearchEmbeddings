using SmartProductCatalog.Entities;

namespace SmartProductCatalog.Repositories;

public interface IProductRepository
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(string? category, int page, int pageSize);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    void Update(Product product);
    void Remove(Product product);
    Task SaveChangesAsync();
}
