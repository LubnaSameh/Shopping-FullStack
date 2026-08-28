using Shoping.BLL.DTOs;
using Shoping.DAL.Entities;

namespace Shoping.BLL.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CheckoutDto checkoutDto, string? userId, string? sessionId);
    Task<OrderDto?> GetOrderByIdAsync(int id);
    Task<OrderDto?> GetOrderByNumberAsync(string orderNumber);
    Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
    Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus status);
}
