using Microsoft.AspNetCore.Mvc;
using DesignPatternOrgani.Business.Services;

namespace DesignPatternOrgani.Controllers;

public class ProductController : Controller
{
    private readonly ICatalogService _catalog;

    public ProductController(ICatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Detail(int id)
    {
        var model = await _catalog.GetProductDetailAsync(id);

        if (model is null)
            return NotFound();

        return View(model);
    }
}
