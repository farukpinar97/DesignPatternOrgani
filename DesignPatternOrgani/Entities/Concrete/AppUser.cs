using Microsoft.AspNetCore.Identity;

namespace DesignPatternOrgani.Entities.Concrete
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = null!;
        public string? Address { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    public class AppRole : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}
