using DesignPatternOrgani.Entities.Common;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }

        public decimal Price { get; set; }             
        public decimal? DiscountPrice { get; set; }     
        public int Stock { get; set; }
        public int MaxOrderQuantity { get; set; } = 10; 

        public string ImageUrl { get; set; } = null!;   
        public string? HoverImageUrl { get; set; }      
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

   
        public decimal CurrentPrice => DiscountPrice ?? Price;
        public int DiscountRate => DiscountPrice.HasValue && Price > 0
            ? (int)Math.Round((1 - DiscountPrice.Value / Price) * 100)
            : 0;
    }
}
