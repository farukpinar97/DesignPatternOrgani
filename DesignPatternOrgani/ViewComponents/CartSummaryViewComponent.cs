using Microsoft.AspNetCore.Mvc;
using DesignPatternOrgani.Business.Services;

namespace DesignPatternOrgani.ViewComponents;


public class CartSummaryViewComponent : ViewComponent
{
    private readonly ICartService _cart;

    public CartSummaryViewComponent(ICartService cart) => _cart = cart;

    public async Task<IViewComponentResult> InvokeAsync(string mode = "badge")
    {
        var model = await _cart.GetCartAsync();
        return mode == "panel" ? View("Panel", model) : View(model);
    }
}
