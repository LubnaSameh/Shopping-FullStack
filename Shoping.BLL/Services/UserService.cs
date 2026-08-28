using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var ordersCount = await _unitOfWork.Orders.CountAsync(o => o.UserId == user.Id);

            userDtos.Add(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Address = user.Address,
                City = user.City,
                AvatarUrl = user.AvatarUrl,
                Role = roles.FirstOrDefault() ?? "Customer",
                CreatedAt = user.CreatedAt,
                OrdersCount = ordersCount
            });
        }

        return userDtos;
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var ordersCount = await _unitOfWork.Orders.CountAsync(o => o.UserId == user.Id);

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber ?? "",
            Address = user.Address,
            City = user.City,
            AvatarUrl = user.AvatarUrl,
            Role = roles.FirstOrDefault() ?? "Customer",
            CreatedAt = user.CreatedAt,
            OrdersCount = ordersCount
        };
    }

    public async Task<bool> ToggleAdminRoleAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
        if (isAdmin)
        {
            await _userManager.RemoveFromRoleAsync(user, "Admin");
            await _userManager.AddToRoleAsync(user, "Customer");
        }
        else
        {
            await _userManager.RemoveFromRoleAsync(user, "Customer");
            await _userManager.AddToRoleAsync(user, "Admin");
        }

        return true;
    }
}
