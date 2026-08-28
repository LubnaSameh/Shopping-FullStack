using Shoping.BLL.DTOs;
using Shoping.BLL.Interfaces;
using Shoping.DAL.Entities;
using Shoping.DAL.Repositories;

namespace Shoping.BLL.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICartService _cartService;

    public OrderService(IUnitOfWork unitOfWork, ICartService cartService)
    {
        _unitOfWork = unitOfWork;
        _cartService = cartService;
    }

    public async Task<OrderDto> CreateOrderAsync(CheckoutDto checkoutDto, string? userId, string? sessionId)
    {
        var cart = await _cartService.GetCartAsync(userId, sessionId);
        if (!cart.Items.Any())
        {
            throw new InvalidOperationException("Shopping cart is empty.");
        }

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            OrderNumber = "ORD-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N")[..5].ToUpper(),
            ShippingFullName = checkoutDto.FullName,
            ShippingAddress = checkoutDto.Address,
            ShippingCity = checkoutDto.City,
            ShippingPhone = checkoutDto.Phone,
            ShippingPostalCode = checkoutDto.PostalCode,
            Notes = checkoutDto.Notes,
            PaymentMethod = checkoutDto.PaymentMethod,
            PaymentStatus = checkoutDto.PaymentMethod == PaymentMethod.CreditCard ? PaymentStatus.Paid : PaymentStatus.Pending,
            Status = OrderStatus.Pending,
            TotalAmount = cart.SubTotal,
            ShippingCost = cart.ShippingCost,
            DiscountAmount = cart.DiscountAmount,
            FinalAmount = cart.TotalAmount
        };

        foreach (var item in cart.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity = Math.Max(0, product.StockQuantity - item.Quantity);
                _unitOfWork.Products.Update(product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice
                });
            }
        }

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.CompleteAsync();

        await _cartService.ClearCartAsync(userId, sessionId);

        return await GetOrderByIdAsync(order.Id) ?? throw new Exception("Failed to retrieve new order details.");
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _unitOfWork.Orders.GetFirstOrDefaultAsync(
            filter: o => o.Id == id,
            includeProperties: "OrderItems,OrderItems.Product,User"
        );

        return order != null ? MapToDto(order) : null;
    }

    public async Task<OrderDto?> GetOrderByNumberAsync(string orderNumber)
    {
        var order = await _unitOfWork.Orders.GetFirstOrDefaultAsync(
            filter: o => o.OrderNumber == orderNumber,
            includeProperties: "OrderItems,OrderItems.Product,User"
        );

        return order != null ? MapToDto(order) : null;
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync(
            filter: o => o.UserId == userId,
            orderBy: q => q.OrderByDescending(o => o.OrderDate),
            includeProperties: "OrderItems,OrderItems.Product"
        );

        return orders.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync(
            orderBy: q => q.OrderByDescending(o => o.OrderDate),
            includeProperties: "OrderItems,OrderItems.Product,User"
        );

        return orders.Select(MapToDto);
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return false;

        order.Status = status;
        if (status == OrderStatus.Delivered && order.PaymentStatus == PaymentStatus.Pending)
        {
            order.PaymentStatus = PaymentStatus.Paid;
        }

        _unitOfWork.Orders.Update(order);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return false;

        order.PaymentStatus = status;
        _unitOfWork.Orders.Update(order);
        return await _unitOfWork.CompleteAsync() > 0;
    }

    private static OrderDto MapToDto(Order o)
    {
        return new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            UserId = o.UserId,
            CustomerName = o.ShippingFullName,
            CustomerEmail = o.User?.Email,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            ShippingCost = o.ShippingCost,
            DiscountAmount = o.DiscountAmount,
            FinalAmount = o.FinalAmount,
            Status = o.Status,
            PaymentMethod = o.PaymentMethod,
            PaymentStatus = o.PaymentStatus,
            ShippingFullName = o.ShippingFullName,
            ShippingAddress = o.ShippingAddress,
            ShippingCity = o.ShippingCity,
            ShippingPhone = o.ShippingPhone,
            ShippingPostalCode = o.ShippingPostalCode,
            Notes = o.Notes,
            Items = o.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.ProductName,
                ProductImage = oi.Product?.ImageUrl,
                UnitPrice = oi.UnitPrice,
                Quantity = oi.Quantity,
                TotalPrice = oi.TotalPrice
            }).ToList()
        };
    }
}
