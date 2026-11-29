using Microsoft.EntityFrameworkCore;
using SmartProductCatalog.Data;
using SmartProductCatalog.Entities;

namespace SmartProductCatalog.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(string? category, int page, int pageSize)
    {
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(p => p.Category == category);
        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync() => await db.Products.AsNoTracking().Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
    public Task<List<Product>> GetAllAsync() => db.Products.AsNoTracking().ToListAsync();
    public Task<Product?> GetByIdAsync(int id) => db.Products.FirstOrDefaultAsync(p => p.Id == id);
    public Task AddAsync(Product product) => db.Products.AddAsync(product).AsTask();
    public void Update(Product product) => db.Products.Update(product);
    public void Remove(Product product) => db.Products.Remove(product);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
