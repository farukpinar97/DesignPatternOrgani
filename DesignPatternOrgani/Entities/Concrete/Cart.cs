using DesignPatternOrgani.Entities.Common;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class Cart : BaseEntity
    {
        public int? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public Guid? AnonymousId { get; set; }
        public string? CouponCode { get; set; }

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }

    public class CartItem : BaseEntity
    {
        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }  
    }
}
