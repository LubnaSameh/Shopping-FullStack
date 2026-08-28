using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;

namespace Shoping.Presentation.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus status)
    {
        var success = await _orderService.UpdateOrderStatusAsync(orderId, status);
        if (success)
        {
            TempData["Success"] = "Order status updated successfully.";
        }
        else
        {
            TempData["Error"] = "Failed to update order status.";
        }

        return RedirectToAction(nameof(Details), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePaymentStatus(int orderId, PaymentStatus status)
    {
        var success = await _orderService.UpdatePaymentStatusAsync(orderId, status);
        if (success)
        {
            TempData["Success"] = "Payment status updated successfully.";
        }
        else
        {
            TempData["Error"] = "Failed to update payment status.";
        }

        return RedirectToAction(nameof(Details), new { id = orderId });
    }
}
