using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartProductCatalog.Models;
using SmartProductCatalog.Services;

namespace SmartProductCatalog.Controllers;


public class ProductsController(IProductService service) : Controller
{
    public async Task<IActionResult> Index(string? category, int page = 1) => View(await service.GetPagedAsync(category, page, 8));
    public async Task<IActionResult> Details(int id) => View(await service.GetRequiredAsync(id));

    public IActionResult Create() => View(new ProductInputModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductInputModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await service.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id) => View(ProductInputModel.From(await service.GetRequiredAsync(id)));
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductInputModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await service.UpdateAsync(id, model);
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id) => View(await service.GetRequiredAsync(id));
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateEmbeddings()
    {
        await service.GenerateEmbeddingsAsync();
        return RedirectToAction(nameof(Index));
    }
}
