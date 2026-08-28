namespace Shoping.BLL.DTOs;

public class DashboardStatsDto
{
    public decimal TotalSales { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int LowStockCount { get; set; }
    public List<OrderDto> RecentOrders { get; set; } = new();
    public List<ProductDto> LowStockProducts { get; set; } = new();
    public List<string> MonthlyLabels { get; set; } = new();
    public List<decimal> MonthlySales { get; set; } = new();
    public List<string> CategoryLabels { get; set; } = new();
    public List<int> CategoryProductCounts { get; set; } = new();
}
