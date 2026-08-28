using Shoping.BLL.DTOs;

namespace Shoping.BLL.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<bool> ToggleAdminRoleAsync(string userId);
}
