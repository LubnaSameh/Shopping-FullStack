namespace Shoping.BLL.DTOs;

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
}

public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public decimal SubTotal => Items.Sum(i => i.TotalPrice);
    public decimal ShippingCost => SubTotal > 0 ? (SubTotal >= 1000 ? 0 : 50) : 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TotalAmount => SubTotal + ShippingCost - DiscountAmount;
    public int TotalQuantity => Items.Sum(i => i.Quantity);
}
