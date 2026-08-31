using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.Areas.Admin.Models;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IUnitOfWork _uow;

    public ProductsController(IUnitOfWork uow) => _uow = uow;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _uow.Products.Query().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Name.Contains(q));

        ViewBag.Query = q;
        return View(await query.OrderByDescending(p => p.Id).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await FillCategoriesAsync();
        return View(new ProductFormVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormVm model)
    {
        if (!await ValidateAsync(model))
        {
            await FillCategoriesAsync();
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            Slug = Slugify(model.Name),
            ShortDescription = model.ShortDescription,
            Description = model.Description,
            CategoryId = model.CategoryId,
            Price = model.Price,
            DiscountPrice = model.DiscountPrice,
            Stock = model.Stock,
            MaxOrderQuantity = model.MaxOrderQuantity,
            ImageUrl = model.ImageUrl,
            HoverImageUrl = model.HoverImageUrl,
            IsFeatured = model.IsFeatured,
            IsActive = model.IsActive
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();

        AppLogger.Instance.Info($"Ürün eklendi: {product.Name} (#{product.Id})", "Admin/Products");
        TempData["Success"] = "Ürün eklendi.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _uow.Products.GetByIdAsync(id);
        if (p is null) return NotFound();

        await FillCategoriesAsync();

        return View(new ProductFormVm
        {
            Id = p.Id,
            Name = p.Name,
            ShortDescription = p.ShortDescription,
            Description = p.Description,
            CategoryId = p.CategoryId,
            Price = p.Price,
            DiscountPrice = p.DiscountPrice,
            Stock = p.Stock,
            MaxOrderQuantity = p.MaxOrderQuantity,
            ImageUrl = p.ImageUrl,
            HoverImageUrl = p.HoverImageUrl,
            IsFeatured = p.IsFeatured,
            IsActive = p.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormVm model)
    {
        if (!await ValidateAsync(model))
        {
            await FillCategoriesAsync();
            return View(model);
        }

        var p = await _uow.Products.GetByIdAsync(model.Id);
        if (p is null) return NotFound();

        p.Name = model.Name;
        p.Slug = Slugify(model.Name);
        p.ShortDescription = model.ShortDescription;
        p.Description = model.Description;
        p.CategoryId = model.CategoryId;
        p.Price = model.Price;
        p.DiscountPrice = model.DiscountPrice;
        p.Stock = model.Stock;
        p.MaxOrderQuantity = model.MaxOrderQuantity;
        p.ImageUrl = model.ImageUrl;
        p.HoverImageUrl = model.HoverImageUrl;
        p.IsFeatured = model.IsFeatured;
        p.IsActive = model.IsActive;

        _uow.Products.Update(p);
        await _uow.SaveChangesAsync();

        AppLogger.Instance.Info($"Ürün güncellendi: {p.Name} (#{p.Id})", "Admin/Products");
        TempData["Success"] = "Ürün güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _uow.Products.GetByIdAsync(id);
        if (p is null) return NotFound();

        // Siparişi olan ürün silinmez, pasife çekilir
        var hasOrders = await _uow.OrderItems.AnyAsync(i => i.ProductId == id);

        if (hasOrders)
        {
            p.IsActive = false;
            _uow.Products.Update(p);
            TempData["Success"] = $"{p.Name} siparişlerde kullanıldığı için silinmedi, pasife alındı.";
        }
        else
        {
            _uow.Products.Remove(p);
            TempData["Success"] = $"{p.Name} silindi.";
        }

        await _uow.SaveChangesAsync();
        AppLogger.Instance.Warning($"Ürün silme işlemi: {p.Name} (#{p.Id})", "Admin/Products");

        return RedirectToAction(nameof(Index));
    }

    // ---------- yardımcılar ----------

    private async Task<bool> ValidateAsync(ProductFormVm model)
    {
        if (model.DiscountPrice.HasValue && model.DiscountPrice >= model.Price)
            ModelState.AddModelError(nameof(model.DiscountPrice), "İndirimli fiyat liste fiyatından küçük olmalıdır.");

        if (!await _uow.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Geçersiz kategori.");

        return ModelState.IsValid;
    }

    private async Task FillCategoriesAsync()
    {
        var categories = await _uow.Categories.Query().OrderBy(c => c.DisplayOrder).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
    }

    private static string Slugify(string text)
    {
        var map = new Dictionary<char, char>
        {
            ['ç'] = 'c', ['ğ'] = 'g', ['ı'] = 'i', ['ö'] = 'o', ['ş'] = 's', ['ü'] = 'u'
        };

        var chars = text.ToLowerInvariant()
            .Select(c => map.TryGetValue(c, out var r) ? r : c)
            .Select(c => char.IsLetterOrDigit(c) ? c : '-');

        var slug = new string(chars.ToArray());
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }
}
