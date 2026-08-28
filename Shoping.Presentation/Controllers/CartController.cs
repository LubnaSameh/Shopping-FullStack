using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.Interfaces;

namespace Shoping.Presentation.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private (string? userId, string sessionId) GetUserOrSession()
    {
        string? userId = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
        string? sessionId = HttpContext.Session.GetString("SessionId");
        if (string.IsNullOrEmpty(sessionId))
        {
            sessionId = Guid.NewGuid().ToString();
            HttpContext.Session.SetString("SessionId", sessionId);
        }
        return (userId, sessionId);
    }

    public async Task<IActionResult> Index()
    {
        var (userId, sessionId) = GetUserOrSession();
        var cart = await _cartService.GetCartAsync(userId, sessionId);
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, bool isAjax = false)
    {
        var (userId, sessionId) = GetUserOrSession();
        await _cartService.AddToCartAsync(productId, quantity, userId, sessionId);

        if (isAjax || Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            var count = await _cartService.GetCartItemsCountAsync(userId, sessionId);
            return Json(new { success = true, count, message = "Product added to cart successfully!" });
        }

        TempData["Success"] = "Product added to cart successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var (userId, sessionId) = GetUserOrSession();
        await _cartService.UpdateQuantityAsync(cartItemId, quantity, userId, sessionId);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            var cart = await _cartService.GetCartAsync(userId, sessionId);
            return Json(new
            {
                success = true,
                subTotal = cart.SubTotal.ToString("N0"),
                shippingCost = cart.ShippingCost.ToString("N0"),
                totalAmount = cart.TotalAmount.ToString("N0"),
                count = cart.TotalQuantity
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int cartItemId)
    {
        var (userId, sessionId) = GetUserOrSession();
        await _cartService.RemoveFromCartAsync(cartItemId, userId, sessionId);

        TempData["Success"] = "Item removed from cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ClearCart()
    {
        var (userId, sessionId) = GetUserOrSession();
        await _cartService.ClearCartAsync(userId, sessionId);

        TempData["Success"] = "Shopping cart has been cleared.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetCartCount()
    {
        var (userId, sessionId) = GetUserOrSession();
        var count = await _cartService.GetCartItemsCountAsync(userId, sessionId);
        return Json(new { count });
    }
}
