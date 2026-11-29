using SmartProductCatalog.Entities;
using SmartProductCatalog.Models;
using SmartProductCatalog.Repositories;
using SmartProductCatalog.Services;

namespace SmartProductCatelog.Tests;

public class ProductTests
{
    [Fact]
    public void CosineSimilarity_ReturnsOneForIdenticalVectors() => Assert.Equal(1, VectorMath.CosineSimilarity([1, 0], [1, 0]), 5);

    [Fact]
    public async Task CreateAsync_SavesProductAndEmbedding()
    {
        var repository = new FakeRepository();
        var service = new ProductService(repository, new FakeEmbedding());
        await service.CreateAsync(new ProductInputModel { Name = "Shoe", Description = "Run", Category = "Shoes", Price = 10 });
        Assert.Single(repository.Products);
        Assert.NotEqual("[]", repository.Products[0].Embedding);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProductAndEmbedding()
    {
        var repository = new FakeRepository { Products = [new Product { Id = 1, Name = "Old", Description = "Old", Category = "Shoes", Price = 1 }] };
        var service = new ProductService(repository, new FakeEmbedding());
        await service.UpdateAsync(1, new ProductInputModel { Name = "New", Description = "Run", Category = "Shoes", Price = 10 });
        Assert.Equal("New", repository.Products[0].Name);
        Assert.NotEqual("[]", repository.Products[0].Embedding);
    }

    private sealed class FakeEmbedding : IEmbeddingService { public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default) => Task.FromResult(new[] { 1f, 0f }); }
    private sealed class FakeRepository : IProductRepository
    {
        public List<Product> Products { get; set; } = [];
        public Task AddAsync(Product product) { product.Id = Products.Count + 1; Products.Add(product); return Task.CompletedTask; }
        public IReadOnlyList<string> Categories => Products.Select(p => p.Category).Distinct().ToList();
        public Task<IReadOnlyList<string>> GetCategoriesAsync() => Task.FromResult(Categories);
        public Task<List<Product>> GetAllAsync() => Task.FromResult(Products);
        public Task<Product?> GetByIdAsync(int id) => Task.FromResult(Products.FirstOrDefault(p => p.Id == id));
        public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(string? category, int page, int pageSize) => Task.FromResult(((IReadOnlyList<Product>)Products, Products.Count));
        public void Update(Product product) { }
        public void Remove(Product product) => Products.Remove(product);
        public Task SaveChangesAsync() => Task.CompletedTask;
    }
}
