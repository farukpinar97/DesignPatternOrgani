using System.ComponentModel.DataAnnotations;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Areas.Admin.Models;

public class DashboardVm
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int UserCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public int PendingOrderCount { get; set; }
    public decimal AverageOrderValue => OrderCount == 0 ? 0 : TotalRevenue / OrderCount;

    public List<StockTickVm> StockHealth { get; set; } = new();
    public int OutOfStockCount => StockHealth.Count(s => s.Level == StockLevel.Out);
    public int LowStockCount => StockHealth.Count(s => s.Level == StockLevel.Low);

    public List<LowStockItemVm> LowStockItems { get; set; } = new();
    public List<TopProductVm> TopProducts { get; set; } = new();
    public List<OrderListItemVm> RecentOrders { get; set; } = new();
    public List<string> RecentLogs { get; set; } = new();
}

public enum StockLevel { Out, Low, Healthy }

public class StockTickVm
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public int Stock { get; set; }
    public StockLevel Level => Stock == 0 ? StockLevel.Out : Stock <= 5 ? StockLevel.Low : StockLevel.Healthy;
}

public class LowStockItemVm
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public int Stock { get; set; }
}

public class TopProductVm
{
    public string Name { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public int SoldQuantity { get; set; }
    public decimal Revenue { get; set; }
}

public class ProductFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(200)]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kısa Açıklama")]
    public string? ShortDescription { get; set; }

    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    [Display(Name = "Liste Fiyatı")]
    public decimal Price { get; set; }

    [Display(Name = "İndirimli Fiyat")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Stok negatif olamaz.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }

    [Range(1, 100)]
    [Display(Name = "Maks. Sipariş Adedi")]
    public int MaxOrderQuantity { get; set; } = 10;

    [Required(ErrorMessage = "Görsel dosya adı zorunludur.")]
    [Display(Name = "Görsel (örn. product1.png)")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Hover Görseli")]
    public string? HoverImageUrl { get; set; }

    [Display(Name = "Öne Çıkan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}

public class CategoryFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Görsel (örn. cat1.png)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Sıra")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}

public class OrderListItemVm
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public decimal GrandTotal { get; set; }
    public OrderStatus Status { get; set; }
    public int ItemCount { get; set; }
}
