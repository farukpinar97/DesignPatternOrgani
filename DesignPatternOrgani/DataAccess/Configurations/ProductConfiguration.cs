using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.DataAccess.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> b)
        {
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Slug).IsRequired().HasMaxLength(200);
            b.HasIndex(x => x.Slug).IsUnique();
            b.Property(x => x.Price).HasPrecision(18, 2);
            b.Property(x => x.DiscountPrice).HasPrecision(18, 2);
            b.Ignore(x => x.CurrentPrice);
            b.Ignore(x => x.DiscountRate);

            b.HasOne(x => x.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> b)
        {
            b.Property(x => x.SubTotal).HasPrecision(18, 2);
            b.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            b.Property(x => x.ShippingCost).HasPrecision(18, 2);
            b.Property(x => x.GrandTotal).HasPrecision(18, 2);
            b.Property(x => x.OrderNumber).HasMaxLength(30);
            b.HasIndex(x => x.OrderNumber).IsUnique();
        }
    }

    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> b)
        {
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.Ignore(x => x.LineTotal);
            b.HasOne(x => x.Product).WithMany()
             .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> b)
        {
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.HasOne(x => x.Product).WithMany()
             .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> b)
        {
            b.Property(x => x.Value).HasPrecision(18, 2);
            b.Property(x => x.MinimumCartAmount).HasPrecision(18, 2);
            b.Property(x => x.Code).HasMaxLength(30);
            b.HasIndex(x => x.Code).IsUnique();
        }
    }
}
