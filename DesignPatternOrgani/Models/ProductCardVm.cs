namespace DesignPatternOrgani.Models;

public class ProductCardVm
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;
    public string? HoverImageUrl { get; set; }

    public string CategoryName { get; set; } = null!;
    public string BadgeCssClass { get; set; } = "badge_meats";

    public decimal Price { get; set; }
    public decimal CurrentPrice { get; set; }
    public int DiscountRate { get; set; }

    public int Stock { get; set; }
    public bool InStock => Stock > 0;

    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}
