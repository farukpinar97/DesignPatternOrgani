namespace DesignPatternOrgani.Models;

public class ShopFilterVm
{
    public List<int> Categories { get; set; } = new();
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Search { get; set; }
    public string Sort { get; set; } = "popularity";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class SidebarCategoryVm
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int ProductCount { get; set; }
    public bool IsSelected { get; set; }
}

public class ShopViewModel
{
    public ShopFilterVm Filter { get; set; } = new();

    public List<ProductCardVm> Products { get; set; } = new();
    public List<SidebarCategoryVm> Categories { get; set; } = new();
    public List<ProductCardVm> TrendingProducts { get; set; } = new();

    public decimal PriceFloor { get; set; }
    public decimal PriceCeiling { get; set; }

    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)Math.Max(Filter.PageSize, 1));
    public int FirstItemIndex => TotalCount == 0 ? 0 : (Filter.Page - 1) * Filter.PageSize + 1;
    public int LastItemIndex => Math.Min(Filter.Page * Filter.PageSize, TotalCount);

    public string QueryFor(int page, string? sort = null)
    {
        var parts = new List<string>();

        foreach (var id in Filter.Categories)
            parts.Add($"categories={id}");

        if (Filter.MinPrice.HasValue)
            parts.Add($"minPrice={Filter.MinPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}");

        if (Filter.MaxPrice.HasValue)
            parts.Add($"maxPrice={Filter.MaxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}");

        if (!string.IsNullOrWhiteSpace(Filter.Search))
            parts.Add($"search={Uri.EscapeDataString(Filter.Search)}");

        parts.Add($"sort={sort ?? Filter.Sort}");
        parts.Add($"page={page}");

        return "/Shop?" + string.Join("&", parts);
    }
}
