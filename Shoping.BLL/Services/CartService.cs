using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CartSummaryDto> GetCartAsync(string? userId, string? sessionId)
    {
        var items = await _unitOfWork.CartItems.GetAllAsync(
            filter: c => (!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                         (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId),
            includeProperties: "Product"
        );

        var summary = new CartSummaryDto
        {
            Items = items.Where(i => i.Product != null).Select(i => new CartItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product!.Name,
                ProductImage = i.Product.ImageUrl,
                UnitPrice = i.Product.EffectivePrice,
                Quantity = i.Quantity,
                AvailableStock = i.Product.StockQuantity
            }).ToList()
        };

        return summary;
    }

    public async Task AddToCartAsync(int productId, int quantity, string? userId, string? sessionId)
    {
        if (quantity <= 0) quantity = 1;

        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null || product.StockQuantity <= 0) return;

        var existingItem = await _unitOfWork.CartItems.GetFirstOrDefaultAsync(
            c => c.ProductId == productId &&
                 ((!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                  (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId))
        );

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            if (existingItem.Quantity > product.StockQuantity)
            {
                existingItem.Quantity = product.StockQuantity;
            }
            _unitOfWork.CartItems.Update(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                ProductId = productId,
                Quantity = Math.Min(quantity, product.StockQuantity),
                UserId = userId,
                SessionId = sessionId,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.CartItems.AddAsync(cartItem);
        }

        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateQuantityAsync(int cartItemId, int quantity, string? userId, string? sessionId)
    {
        var item = await _unitOfWork.CartItems.GetFirstOrDefaultAsync(
            c => c.Id == cartItemId &&
                 ((!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                  (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId)),
            includeProperties: "Product"
        );

        if (item != null)
        {
            if (quantity <= 0)
            {
                _unitOfWork.CartItems.Remove(item);
            }
            else
            {
                var maxStock = item.Product?.StockQuantity ?? quantity;
                item.Quantity = Math.Min(quantity, maxStock);
                _unitOfWork.CartItems.Update(item);
            }
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task RemoveFromCartAsync(int cartItemId, string? userId, string? sessionId)
    {
        var item = await _unitOfWork.CartItems.GetFirstOrDefaultAsync(
            c => c.Id == cartItemId &&
                 ((!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                  (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId))
        );

        if (item != null)
        {
            _unitOfWork.CartItems.Remove(item);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task ClearCartAsync(string? userId, string? sessionId)
    {
        var items = await _unitOfWork.CartItems.GetAllAsync(
            filter: c => (!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                         (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId)
        );

        if (items.Any())
        {
            _unitOfWork.CartItems.RemoveRange(items);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task<int> GetCartItemsCountAsync(string? userId, string? sessionId)
    {
        var items = await _unitOfWork.CartItems.GetAllAsync(
            filter: c => (!string.IsNullOrEmpty(userId) && c.UserId == userId) ||
                         (!string.IsNullOrEmpty(sessionId) && c.SessionId == sessionId)
        );
        return items.Sum(i => i.Quantity);
    }
}
