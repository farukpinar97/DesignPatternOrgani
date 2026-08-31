namespace DesignPatternOrgani.Models;

public class HomeViewModel
{
    public List<CategoryTabVm> CategoryTabs { get; set; } = new();
    public List<ProductCardVm> FeaturedProducts { get; set; } = new();
}

public class CategoryTabVm
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public List<ProductCardVm> Products { get; set; } = new();
}
