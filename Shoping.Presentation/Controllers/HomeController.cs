using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.Interfaces;
using Shoping.Presentation.Models;

namespace Shoping.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public HomeController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var featuredProducts = await _productService.GetFeaturedProductsAsync(8);
        var trendingProducts = await _productService.GetTrendingProductsAsync(8);
        var categories = await _categoryService.GetFeaturedCategoriesAsync();

        ViewBag.FeaturedProducts = featuredProducts;
        ViewBag.TrendingProducts = trendingProducts;
        ViewBag.Categories = categories;

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
