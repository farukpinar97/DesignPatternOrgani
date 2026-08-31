using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.DataAccess.Context;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.DataAccess.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<List<Product>> GetFeaturedAsync(int take = 8)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderByDescending(p => p.CreatedDate)
            .Take(take)
            .ToListAsync();

    public async Task<Product?> GetDetailBySlugAsync(string slug)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Reviews.Where(r => r.IsApproved))
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);

    public async Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int take = 4)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive && p.CategoryId == categoryId && p.Id != excludeProductId)
            .Take(take)
            .ToListAsync();

    public async Task<(decimal Min, decimal Max)> GetPriceRangeAsync()
    {
        if (!await _dbSet.AnyAsync()) return (0m, 0m);

        var min = await _dbSet.MinAsync(p => p.DiscountPrice ?? p.Price);
        var max = await _dbSet.MaxAsync(p => p.DiscountPrice ?? p.Price);
        return (min, max);
    }
}