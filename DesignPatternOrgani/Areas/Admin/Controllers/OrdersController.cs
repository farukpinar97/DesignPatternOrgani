using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.Areas.Admin.Models;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly IUnitOfWork _uow;

    public OrdersController(IUnitOfWork uow) => _uow = uow;

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var query = _uow.Orders.Query()
            .Include(o => o.AppUser)
            .Include(o => o.Items)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        ViewBag.Status = status;

        var orders = await query.OrderByDescending(o => o.CreatedDate).ToListAsync();

        return View(orders.Select(o => new OrderListItemVm
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CustomerName = o.AppUser?.FullName ?? "-",
            OrderDate = o.CreatedDate,
            GrandTotal = o.GrandTotal,
            Status = o.Status,
            ItemCount = o.Items.Count
        }).ToList());
    }

    public async Task<IActionResult> Detail(int id)
    {
        var order = await _uow.Orders.Query()
            .Include(o => o.AppUser)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
    {
        var order = await _uow.Orders.GetByIdAsync(id);
        if (order is null) return NotFound();

        var previous = order.Status;
        order.Status = status;

        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();

        AppLogger.Instance.Info(
            $"Sipariş {order.OrderNumber} durumu {previous} → {status}", "Admin/Orders");

        TempData["Success"] = "Sipariş durumu güncellendi.";
        return RedirectToAction(nameof(Detail), new { id });
    }
}
