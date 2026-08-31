using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public interface ICatalogService
{
    Task<HomeViewModel> GetHomeDataAsync();
    Task<ShopViewModel> GetShopDataAsync(ShopFilterVm filter);
    Task<ProductDetailViewModel?> GetProductDetailAsync(int id);
}
