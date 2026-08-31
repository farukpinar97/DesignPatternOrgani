using DesignPatternOrgani.Entities.Common;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
