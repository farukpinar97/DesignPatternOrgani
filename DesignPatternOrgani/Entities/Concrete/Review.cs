using DesignPatternOrgani.Entities.Common;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public string AuthorName { get; set; } = null!;
        public int Rating { get; set; }        
        public string Comment { get; set; } = null!;
        public bool IsApproved { get; set; }
    }
}
