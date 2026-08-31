using DesignPatternOrgani.DataAccess.Repositories;
using DesignPatternOrgani.Entities.Common;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.DataAccess.UnitOfWork;

public interface IUnitOfWork : IAsyncDisposable
{
    IProductRepository Products { get; }

    IRepository<Category> Categories { get; }
    IRepository<Cart> Carts { get; }
    IRepository<CartItem> CartItems { get; }
    IRepository<Order> Orders { get; }
    IRepository<OrderItem> OrderItems { get; }
    IRepository<Coupon> Coupons { get; }
    IRepository<Review> Reviews { get; }
    IRepository<LogRecord> Logs { get; }

    IRepository<T> Repository<T>() where T : BaseEntity;

    Task<int> SaveChangesAsync();

    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}