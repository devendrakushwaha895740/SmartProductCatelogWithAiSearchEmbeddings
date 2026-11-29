using System.Text.Json;
using SmartProductCatalog.Entities;
using SmartProductCatalog.Exceptions;
using SmartProductCatalog.Models;
using SmartProductCatalog.Repositories;

namespace SmartProductCatalog.Services;

public class ProductService(IProductRepository repository, IEmbeddingService embeddings) : IProductService
{
    public async Task<ProductListViewModel> GetPagedAsync(string? category, int page, int pageSize)
    {
        page = Math.Max(1, page);
        var result = await repository.GetPagedAsync(category, page, pageSize);
        return new ProductListViewModel(result.Items, await repository.GetCategoriesAsync(), category, page, pageSize, result.TotalCount);
    }

    public async Task<Product> GetRequiredAsync(int id) => await repository.GetByIdAsync(id) ?? throw new ProductNotFoundException(id);
    public Task<IReadOnlyList<Product>> GetAllAsync() => repository.GetAllAsync().ContinueWith(t => (IReadOnlyList<Product>)t.Result);

    public async Task CreateAsync(ProductInputModel model)
    {
        var product = model.ToEntity();
        product.Embedding = JsonSerializer.Serialize(await embeddings.EmbedAsync($"{product.Name}. {product.Description}"));
        await repository.AddAsync(product);
        await repository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, ProductInputModel model)
    {
        var product = await GetRequiredAsync(id);
        model.ApplyTo(product);
        product.Embedding = JsonSerializer.Serialize(await embeddings.EmbedAsync($"{product.Name}. {product.Description}"));
        repository.Update(product);
        await repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetRequiredAsync(id);
        repository.Remove(product);
        await repository.SaveChangesAsync();
    }

    public async Task GenerateEmbeddingsAsync()
    {
        foreach (var product in await repository.GetAllAsync())
        {
            product.Embedding = JsonSerializer.Serialize(await embeddings.EmbedAsync($"{product.Name}. {product.Description}"));
            repository.Update(product);
        }
        await repository.SaveChangesAsync();
    }
}
