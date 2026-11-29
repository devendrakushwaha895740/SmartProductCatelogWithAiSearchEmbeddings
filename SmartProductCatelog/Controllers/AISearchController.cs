using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartProductCatalog.Models;
using SmartProductCatalog.Services;

namespace SmartProductCatalog.Controllers;


public class AISearchController(IProductService products, IEmbeddingService embeddings) : Controller
{
    [HttpGet]
    public IActionResult Index(string? query) => View(new AISearchViewModel { Query = query ?? string.Empty });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AISearchViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var queryVector = await embeddings.EmbedAsync(model.Query);
        var results = new List<ProductSearchResult>();
        foreach (var product in await products.GetAllAsync())
        {
            var vector = JsonSerializer.Deserialize<float[]>(product.Embedding) ?? [];
            var score = VectorMath.CosineSimilarity(queryVector, vector);
            if (score > 0) results.Add(new ProductSearchResult(product, score));
        }
        model.Results = results.OrderByDescending(x => x.Similarity).Take(5).ToList();
        return View(model);
    }
}

public class AISearchViewModel
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Query { get; set; } = string.Empty;
    public IReadOnlyList<ProductSearchResult> Results { get; set; } = [];
}
