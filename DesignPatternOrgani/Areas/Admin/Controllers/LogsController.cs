using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;

namespace DesignPatternOrgani.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class LogsController : Controller
{
    private readonly IUnitOfWork _uow;

    public LogsController(IUnitOfWork uow) => _uow = uow;

    public async Task<IActionResult> Index()
    {
        // Veritabanı logları: DatabaseLogObserver tarafından yazılıyor
        var dbLogs = await _uow.Logs.Query()
            .OrderByDescending(l => l.Id)
            .Take(100)
            .ToListAsync();

        // Dosya logları: Singleton AppLogger'ın bellekteki tamponu
        ViewBag.FileLogs = AppLogger.Instance.GetRecent(50);

        return View(dbLogs);
    }
}
