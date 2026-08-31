using Microsoft.EntityFrameworkCore.Storage;
using DesignPatternOrgani.DataAccess.Context;
using DesignPatternOrgani.DataAccess.Repositories;
using DesignPatternOrgani.Entities.Common;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.DataAccess.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;
    private readonly Dictionary<Type, object> _repositories = new();

    private IProductRepository? _products;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IProductRepository Products => _products ??= new ProductRepository(_context);

    public IRepository<Category> Categories => Repository<Category>();
    public IRepository<Cart> Carts => Repository<Cart>();
    public IRepository<CartItem> CartItems => Repository<CartItem>();
    public IRepository<Order> Orders => Repository<Order>();
    public IRepository<OrderItem> OrderItems => Repository<OrderItem>();
    public IRepository<Coupon> Coupons => Repository<Coupon>();
    public IRepository<Review> Reviews => Repository<Review>();
    public IRepository<LogRecord> Logs => Repository<LogRecord>();

    public IRepository<T> Repository<T>() where T : BaseEntity
    {
        var type = typeof(T);
        if (!_repositories.ContainsKey(type))
            _repositories[type] = new Repository<T>(_context);

        return (IRepository<T>)_repositories[type];
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => _transaction ??= await _context.Database.BeginTransactionAsync();

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction is not null)
                await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction is null) return;

        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
            await _transaction.DisposeAsync();

        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}