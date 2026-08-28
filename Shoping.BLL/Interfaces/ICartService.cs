using Shoping.BLL.DTOs;

namespace Shoping.BLL.Interfaces;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(string? userId, string? sessionId);
    Task AddToCartAsync(int productId, int quantity, string? userId, string? sessionId);
    Task UpdateQuantityAsync(int cartItemId, int quantity, string? userId, string? sessionId);
    Task RemoveFromCartAsync(int cartItemId, string? userId, string? sessionId);
    Task ClearCartAsync(string? userId, string? sessionId);
    Task<int> GetCartItemsCountAsync(string? userId, string? sessionId);
}
