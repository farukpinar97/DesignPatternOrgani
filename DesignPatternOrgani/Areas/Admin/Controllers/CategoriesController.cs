using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.Areas.Admin.Models;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly IUnitOfWork _uow;

    public CategoriesController(IUnitOfWork uow) => _uow = uow;

    public async Task<IActionResult> Index()
        => View(await _uow.Categories.Query()
            .Include(c => c.Products)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync());

    public IActionResult Create() => View(new CategoryFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormVm model)
    {
        if (!ModelState.IsValid) return View(model);

        await _uow.Categories.AddAsync(new Category
        {
            Name = model.Name,
            Slug = Slugify(model.Name),
            ImageUrl = model.ImageUrl,
            BadgeCssClass = "badge_meats",
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive
        });

        await _uow.SaveChangesAsync();
        AppLogger.Instance.Info($"Kategori eklendi: {model.Name}", "Admin/Categories");
        TempData["Success"] = "Kategori eklendi.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _uow.Categories.GetByIdAsync(id);
        if (c is null) return NotFound();

        return View(new CategoryFormVm
        {
            Id = c.Id,
            Name = c.Name,
            ImageUrl = c.ImageUrl,
            DisplayOrder = c.DisplayOrder,
            IsActive = c.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var c = await _uow.Categories.GetByIdAsync(model.Id);
        if (c is null) return NotFound();

        c.Name = model.Name;
        c.Slug = Slugify(model.Name);
        c.ImageUrl = model.ImageUrl;
        c.DisplayOrder = model.DisplayOrder;
        c.IsActive = model.IsActive;

        _uow.Categories.Update(c);
        await _uow.SaveChangesAsync();

        AppLogger.Instance.Info($"Kategori güncellendi: {c.Name}", "Admin/Categories");
        TempData["Success"] = "Kategori güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _uow.Categories.GetByIdAsync(id);
        if (c is null) return NotFound();

        if (await _uow.Products.AnyAsync(p => p.CategoryId == id))
        {
            TempData["Error"] = "Bu kategoride ürün var, önce ürünleri taşıyın veya silin.";
            return RedirectToAction(nameof(Index));
        }

        _uow.Categories.Remove(c);
        await _uow.SaveChangesAsync();

        AppLogger.Instance.Warning($"Kategori silindi: {c.Name}", "Admin/Categories");
        TempData["Success"] = "Kategori silindi.";

        return RedirectToAction(nameof(Index));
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
