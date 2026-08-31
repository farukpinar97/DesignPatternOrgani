using DesignPatternOrgani.Entities.Common;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class Coupon : BaseEntity
    {
        public string Code { get; set; } = null!;
        public DiscountType DiscountType { get; set; }
        public decimal Value { get; set; }
        public decimal MinimumCartAmount { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
