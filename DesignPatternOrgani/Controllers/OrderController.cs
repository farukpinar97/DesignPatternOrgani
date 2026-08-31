using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DesignPatternOrgani.Business.Services;
using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly IOrderService _orders;
    private readonly ICartService _cart;

    public OrderController(IOrderService orders, ICartService cart)
    {
        _orders = orders;
        _cart = cart;
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = await _cart.GetCartAsync();

        if (cart.IsEmpty)
            return RedirectToAction("Index", "Cart");

        return View(new CheckoutViewModel { Cart = cart });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        model.Cart = await _cart.GetCartAsync();

        if (!ModelState.IsValid)
            return View(model);

        var result = await _orders.CreateOrderAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["OrderNumber"] = result.OrderNumber;
        return RedirectToAction(nameof(Success));
    }

    [HttpGet]
    public IActionResult Success()
    {
        if (TempData["OrderNumber"] is not string orderNumber)
            return RedirectToAction("Index", "Home");

        ViewBag.OrderNumber = orderNumber;
        return View();
    }
}
