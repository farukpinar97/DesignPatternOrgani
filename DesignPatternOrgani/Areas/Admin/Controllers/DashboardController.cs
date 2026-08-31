using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.Areas.Admin.Models;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(IUnitOfWork uow, UserManager<AppUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _uow.Orders.Query()
            .Include(o => o.AppUser)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync();

        var products = await _uow.Products.Query()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .ToListAsync();

        var validOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        var topProducts = validOrders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.ProductId)
            .Select(g => new TopProductVm
            {
                Name = g.First().ProductName,
                ImageUrl = products.FirstOrDefault(p => p.Id == g.Key)?.ImageUrl ?? "product1.png",
                SoldQuantity = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.UnitPrice * i.Quantity)
            })
            .OrderByDescending(t => t.SoldQuantity)
            .Take(5)
            .ToList();

        var model = new DashboardVm
        {
            ProductCount = products.Count,
            CategoryCount = await _uow.Categories.CountAsync(),
            OrderCount = orders.Count,
            UserCount = await _userManager.Users.CountAsync(),
            TotalRevenue = validOrders.Sum(o => o.GrandTotal),
            PendingOrderCount = orders.Count(o => o.Status == OrderStatus.Pending),

            StockHealth = products
                .OrderBy(p => p.Stock)
                .Select(p => new StockTickVm { ProductId = p.Id, Name = p.Name, Stock = p.Stock })
                .ToList(),

            LowStockItems = products
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .Take(6)
                .Select(p => new LowStockItemVm
                {
                    Id = p.Id,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl,
                    CategoryName = p.Category?.Name ?? "-",
                    Stock = p.Stock
                })
                .ToList(),

            TopProducts = topProducts,

            RecentOrders = orders.Take(6).Select(o => new OrderListItemVm
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.AppUser?.FullName ?? "-",
                OrderDate = o.CreatedDate,
                GrandTotal = o.GrandTotal,
                Status = o.Status,
                ItemCount = o.Items.Count
            }).ToList(),

            RecentLogs = AppLogger.Instance.GetRecent(12).ToList()
        };

        return View(model);
    }
}
