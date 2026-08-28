using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoping.BLL.Interfaces;

namespace Shoping.Presentation.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRole(string userId)
    {
        var success = await _userService.ToggleAdminRoleAsync(userId);
        if (success)
        {
            TempData["Success"] = "User role updated successfully.";
        }
        else
        {
            TempData["Error"] = "Failed to update user role.";
        }

        return RedirectToAction(nameof(Index));
    }
}
