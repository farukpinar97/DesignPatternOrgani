namespace DesignPatternOrgani.Models;

public class CartViewModel
{
    public List<CartLineVm> Lines { get; set; } = new();

    public decimal SubTotal => Lines.Sum(l => l.LineTotal);
    public int TotalQuantity => Lines.Sum(l => l.Quantity);
    public bool IsEmpty => Lines.Count == 0;

    public decimal DiscountAmount { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal GrandTotal => SubTotal - DiscountAmount + ShippingCost;

    public string? CouponCode { get; set; }
    public string DiscountStrategyName { get; set; } = "İndirim yok";
    public string ShippingStrategyName { get; set; } = "Standart kargo";
    public decimal FreeShippingThreshold { get; set; }
    public decimal AmountToFreeShipping => Math.Max(0, FreeShippingThreshold - SubTotal);
}

public class CartLineVm
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MaxOrderQuantity { get; set; }
    public int Stock { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CartOperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public decimal SubTotal { get; set; }
}
