using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;

namespace Shoping.Presentation.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(ICartService cartService, IOrderService orderService, UserManager<ApplicationUser> userManager)
    {
        _cartService = cartService;
        _orderService = orderService;
        _userManager = userManager;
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

        if (!cart.Items.Any())
        {
            TempData["Warning"] = "Your cart is empty. Please add items before checking out.";
            return RedirectToAction("Index", "Cart");
        }

        var model = new CheckoutDto
        {
            Cart = cart
        };

        if (userId != null)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                model.FullName = user.FullName;
                model.Email = user.Email ?? "";
                model.Phone = user.PhoneNumber ?? "";
                model.Address = user.Address ?? "";
                model.City = user.City ?? "";
                model.PostalCode = user.PostalCode;
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessOrder(CheckoutDto model)
    {
        var (userId, sessionId) = GetUserOrSession();
        var cart = await _cartService.GetCartAsync(userId, sessionId);

        if (!cart.Items.Any())
        {
            TempData["Error"] = "Your shopping cart is empty!";
            return RedirectToAction("Index", "Cart");
        }

        model.Cart = cart;

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        try
        {
            var order = await _orderService.CreateOrderAsync(model, userId, sessionId);
            TempData["Success"] = "Your order has been placed successfully!";
            return RedirectToAction(nameof(Confirmation), new { orderNumber = order.OrderNumber });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An error occurred while processing your order: " + ex.Message);
            return View("Index", model);
        }
    }

    public async Task<IActionResult> Confirmation(string orderNumber)
    {
        if (string.IsNullOrEmpty(orderNumber))
        {
            return RedirectToAction("Index", "Home");
        }

        var order = await _orderService.GetOrderByNumberAsync(orderNumber);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
