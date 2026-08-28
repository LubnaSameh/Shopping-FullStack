using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;

namespace Shoping.Presentation.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(ProductFilterDto filter)
    {
        filter.PageSize = 20; // More items in admin table
        var result = await _productService.GetFilteredProductsAsync(filter);
        var categories = await _categoryService.GetAllCategoriesAsync();

        ViewBag.Categories = categories;
        ViewBag.Filter = filter;

        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesDropDownList();
        return View(new ProductCreateEditDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateEditDto model, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "products");
            if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
            
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            model.ImageUrl = "/uploads/products/" + fileName;
        }

        if (string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            model.ImageUrl = "https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?w=600&auto=format&fit=crop&q=80";
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDownList(model.CategoryId);
            return View(model);
        }

        await _productService.CreateProductAsync(model);
        TempData["Success"] = "Product created successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetProductForEditAsync(id);
        if (product == null) return NotFound();

        await PopulateCategoriesDropDownList(product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductCreateEditDto model, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "products");
            if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);

            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            model.ImageUrl = "/uploads/products/" + fileName;
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDownList(model.CategoryId);
            return View(model);
        }

        var success = await _productService.UpdateProductAsync(model);
        if (!success) return NotFound();

        TempData["Success"] = "Product updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _productService.DeleteProductAsync(id);
        if (success)
        {
            TempData["Success"] = "Product deleted successfully.";
        }
        else
        {
            TempData["Error"] = "Failed to delete product.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesDropDownList(int? selectedCategoryId = null)
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }
}
