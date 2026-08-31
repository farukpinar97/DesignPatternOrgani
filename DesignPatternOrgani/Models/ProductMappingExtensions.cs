using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Models;

public static class ProductMappingExtensions
{
    public static ProductCardVm ToCardVm(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Slug = p.Slug,
        ImageUrl = p.ImageUrl,
        HoverImageUrl = p.HoverImageUrl,
        CategoryName = p.Category?.Name ?? string.Empty,
        BadgeCssClass = p.Category?.BadgeCssClass ?? "badge_meats",
        Price = p.Price,
        CurrentPrice = p.CurrentPrice,
        DiscountRate = p.DiscountRate,
        Stock = p.Stock,
        AverageRating = p.Reviews is { Count: > 0 } ? Math.Round(p.Reviews.Average(r => r.Rating), 1) : 0,
        ReviewCount = p.Reviews?.Count ?? 0
    };

    public static List<ProductCardVm> ToCardVmList(this IEnumerable<Product> items)
        => items.Select(x => x.ToCardVm()).ToList();
}
