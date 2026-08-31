using Microsoft.AspNetCore.Mvc;
using DesignPatternOrgani.Business.Services;
using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Controllers;

public class ShopController : Controller
{
    private readonly ICatalogService _catalog;

    public ShopController(ICatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Index([FromQuery] ShopFilterVm filter)
    {
        filter.PageSize = 9;

        var model = await _catalog.GetShopDataAsync(filter);

        if (model.TotalCount > 0 && filter.Page > model.TotalPages)
        {
            filter.Page = model.TotalPages;
            model = await _catalog.GetShopDataAsync(filter);
        }

        return View(model);
    }
}
