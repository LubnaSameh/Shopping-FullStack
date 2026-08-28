using Microsoft.AspNetCore.Identity;
using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync(includeProperties: "OrderItems,User");
        var products = await _unitOfWork.Products.GetAllAsync(includeProperties: "Category,Reviews");
        var categories = await _unitOfWork.Categories.GetAllAsync(includeProperties: "Products");
        var users = _userManager.Users.ToList();

        var ordersList = orders.ToList();
        var productsList = products.ToList();

        var stats = new DashboardStatsDto
        {
            TotalSales = ordersList.Where(o => o.PaymentStatus == PaymentStatus.Paid || o.Status == OrderStatus.Delivered).Sum(o => o.FinalAmount),
            TotalOrders = ordersList.Count,
            PendingOrders = ordersList.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Processing),
            TotalProducts = productsList.Count,
            TotalCustomers = users.Count,
            LowStockCount = productsList.Count(p => p.StockQuantity <= 5),
            LowStockProducts = productsList.Where(p => p.StockQuantity <= 5).Take(5).Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                StockQuantity = p.StockQuantity,
                SKU = p.SKU,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name ?? ""
            }).ToList(),
            RecentOrders = ordersList.OrderByDescending(o => o.OrderDate).Take(6).Select(o => new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.ShippingFullName,
                OrderDate = o.OrderDate,
                FinalAmount = o.FinalAmount,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                PaymentMethod = o.PaymentMethod
            }).ToList()
        };

        // Monthly sales calculations for chart (Last 6 Months)
        var months = new List<string>();
        var sales = new List<decimal>();
        var now = DateTime.UtcNow;

        for (int i = 5; i >= 0; i--)
        {
            var date = now.AddMonths(-i);
            var monthName = date.ToString("MMM yyyy");
            months.Add(monthName);

            var monthlyTotal = ordersList
                .Where(o => o.OrderDate.Month == date.Month && o.OrderDate.Year == date.Year)
                .Sum(o => o.FinalAmount);

            sales.Add(monthlyTotal > 0 ? monthlyTotal : (i == 0 ? stats.TotalSales : 0));
        }

        stats.MonthlyLabels = months;
        stats.MonthlySales = sales;

        // Categories breakdown
        foreach (var cat in categories)
        {
            stats.CategoryLabels.Add(cat.Name);
            stats.CategoryProductCounts.Add(cat.Products?.Count ?? 0);
        }

        return stats;
    }
}
