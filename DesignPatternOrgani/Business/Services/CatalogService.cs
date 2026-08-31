using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow) => _uow = uow;

    public async Task<HomeViewModel> GetHomeDataAsync()
    {
        var tabCategories = await _uow.Categories.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Take(3)
            .ToListAsync();

        var tabCategoryIds = tabCategories.Select(c => c.Id).ToList();

        var tabProducts = await _uow.Products.Query()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive && tabCategoryIds.Contains(p.CategoryId))
            .ToListAsync();

        var tabs = tabCategories.Select(c => new CategoryTabVm
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Products = tabProducts
                .Where(p => p.CategoryId == c.Id)
                .Take(6)
                .ToCardVmList()
        }).ToList();

        var featured = await _uow.Products.GetFeaturedAsync(8);

        return new HomeViewModel
        {
            CategoryTabs = tabs,
            FeaturedProducts = featured.Take(4).ToCardVmList()
        };
    }

    public async Task<ShopViewModel> GetShopDataAsync(ShopFilterVm filter)
    {
        if (filter.Page < 1) filter.Page = 1;

        var query = _uow.Products.Query()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .Where(p => p.IsActive);

        if (filter.Categories.Count > 0)
            query = query.Where(p => filter.Categories.Contains(p.CategoryId));

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Name.Contains(filter.Search));

        if (filter.MinPrice.HasValue)
            query = query.Where(p => (p.DiscountPrice ?? p.Price) >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => (p.DiscountPrice ?? p.Price) <= filter.MaxPrice.Value);

        var totalCount = await query.CountAsync();

        query = filter.Sort switch
        {
            "price_asc"  => query.OrderBy(p => p.DiscountPrice ?? p.Price),
            "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
            "name"       => query.OrderBy(p => p.Name),
            "newest"     => query.OrderByDescending(p => p.CreatedDate),
            _            => query.OrderByDescending(p => p.Reviews.Count).ThenBy(p => p.Name)
        };

        var products = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var categories = await _uow.Categories.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new SidebarCategoryVm
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .ToListAsync();

        foreach (var c in categories)
            c.IsSelected = filter.Categories.Contains(c.Id);

        var (floor, ceiling) = await _uow.Products.GetPriceRangeAsync();
        var trending = await _uow.Products.GetFeaturedAsync(3);

        return new ShopViewModel
        {
            Filter = filter,
            Products = products.ToCardVmList(),
            Categories = categories,
            TrendingProducts = trending.ToCardVmList(),
            PriceFloor = Math.Floor(floor),
            PriceCeiling = Math.Ceiling(ceiling),
            TotalCount = totalCount
        };
    }

    public async Task<ProductDetailViewModel?> GetProductDetailAsync(int id)
    {
        var product = await _uow.Products.Query()
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product is null) return null;

        var related = await _uow.Products.GetRelatedAsync(product.CategoryId, product.Id, 4);

        var approved = product.Reviews.Where(r => r.IsApproved).ToList();

        return new ProductDetailViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            HoverImageUrl = product.HoverImageUrl,
            GalleryImages = product.Images.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).ToList(),
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            Price = product.Price,
            CurrentPrice = product.CurrentPrice,
            DiscountRate = product.DiscountRate,
            Stock = product.Stock,
            MaxOrderQuantity = product.MaxOrderQuantity,
            AverageRating = approved.Count > 0 ? Math.Round(approved.Average(r => r.Rating), 1) : 0,
            Reviews = approved
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new ReviewVm
                {
                    AuthorName = r.AuthorName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate
                }).ToList(),
            RelatedProducts = related.ToCardVmList()
        };
    }
}
