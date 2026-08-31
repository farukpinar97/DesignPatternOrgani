using DesignPatternOrgani.Entities.Common;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string? BadgeCssClass { get; set; }
        public int DisplayOrder { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
