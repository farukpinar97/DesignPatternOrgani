namespace DesignPatternOrgani.Models;

public class ProductDetailViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }

    public string ImageUrl { get; set; } = null!;
    public string? HoverImageUrl { get; set; }
    public List<string> GalleryImages { get; set; } = new();

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;

    public decimal Price { get; set; }
    public decimal CurrentPrice { get; set; }
    public int DiscountRate { get; set; }

    public int Stock { get; set; }
    public int MaxOrderQuantity { get; set; }
    public bool InStock => Stock > 0;

    public double AverageRating { get; set; }
    public List<ReviewVm> Reviews { get; set; } = new();
    public int ReviewCount => Reviews.Count;

    public List<ProductCardVm> RelatedProducts { get; set; } = new();
}

public class ReviewVm
{
    public string AuthorName { get; set; } = null!;
    public int Rating { get; set; }
    public string Comment { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
}
