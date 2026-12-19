using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class ManagerDashboardController : Controller
{
    private readonly IManagerDashboardService _dashboardService;

    public ManagerDashboardController(IManagerDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET /manager/index  (mapped in Program.cs)
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Manager Dashboard";
        var vm = await _dashboardService.GetDashboardAsync();
        return View("~/Views/Manager/Dashboard/Index.cshtml", vm);
    }

    // GET /manager/data
    [HttpGet]
    public async Task<IActionResult> Data()
    {
        var vm = await _dashboardService.GetDashboardAsync();

        if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            return RedirectToAction(nameof(Index));

        return PartialView("~/Views/Manager/Dashboard/_DashboardContent.cshtml", vm);
    }

    // GET /manager/trend?period=week|month
    [HttpGet]
    public async Task<IActionResult> Trend(string period = "week")
    {
        var points = await _dashboardService.GetTrendAsync(period);
        return Json(points);
    }
}