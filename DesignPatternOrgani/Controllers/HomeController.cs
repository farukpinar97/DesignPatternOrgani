using Microsoft.AspNetCore.Mvc;
using DesignPatternOrgani.Business.Services;

namespace DesignPatternOrgani.Controllers;

public class HomeController : Controller
{
    private readonly ICatalogService _catalog;

    public HomeController(ICatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Index()
    {
        var model = await _catalog.GetHomeDataAsync();
        return View(model);
    }
}
