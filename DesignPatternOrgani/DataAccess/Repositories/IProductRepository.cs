using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.DataAccess.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetFeaturedAsync(int take = 8);
    Task<Product?> GetDetailBySlugAsync(string slug);
    Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int take = 4);
    Task<(decimal Min, decimal Max)> GetPriceRangeAsync();
}