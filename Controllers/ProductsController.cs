using Microsoft.AspNetCore.Mvc;
using ProductInventory.Data;
using ProductInventory.Models;
using ProductInventory.ViewModels;

namespace ProductInventory.Controllers;

public sealed class ProductsController(IProductRepository productRepository) : Controller
{
    private readonly IProductRepository _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

    public async Task<IActionResult> Index()
    {
        var products = await _productRepository.GetAllAsync();
        return View(products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProductEditorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEditorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var productName = model.Name.Trim();

        await _productRepository.CreateAsync(new Product
        {
            Name = productName,
            Price = model.Price
        });

        TempData["StatusMessage"] = $"{productName} was added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(new ProductEditorViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductEditorViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var productName = model.Name.Trim();
        var updated = await _productRepository.UpdateAsync(new Product
        {
            Id = model.Id,
            Name = productName,
            Price = model.Price
        });

        if (!updated)
        {
            return NotFound();
        }

        TempData["StatusMessage"] = $"{productName} was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _productRepository.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        TempData["StatusMessage"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }
}
