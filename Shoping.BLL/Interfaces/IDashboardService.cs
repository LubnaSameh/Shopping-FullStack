using Shoping.BLL.DTOs;

namespace Shoping.BLL.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
}
