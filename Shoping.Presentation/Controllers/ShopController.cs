using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;

namespace Shoping.Presentation.Controllers;

public class ShopController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ShopController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(ProductFilterDto filter)
    {
        var result = await _productService.GetFilteredProductsAsync(filter);
        var categories = await _categoryService.GetAllCategoriesAsync();

        ViewBag.Categories = categories;
        ViewBag.Filter = filter;

        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var relatedProducts = await _productService.GetRelatedProductsAsync(product.CategoryId, product.Id, 4);
        ViewBag.RelatedProducts = relatedProducts;

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(ReviewDto reviewDto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in the rating and comment correctly.";
            return RedirectToAction(nameof(Details), new { id = reviewDto.ProductId });
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            reviewDto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            reviewDto.ReviewerName = User.Identity.Name;
        }

        var success = await _productService.AddReviewAsync(reviewDto);
        if (success)
        {
            TempData["Success"] = "Thank you! Your review has been submitted.";
        }
        else
        {
            TempData["Error"] = "An error occurred while submitting your review.";
        }

        return RedirectToAction(nameof(Details), new { id = reviewDto.ProductId });
    }
}
