using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Staff;

[Authorize(Policy = "StaffOrManager")]
public class StaffDashboardController : Controller
{
    private readonly IStaffDashboardService _dashboardService;

    public StaffDashboardController(IStaffDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET /staff/index  (mapped in Program.cs)
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard";
        var vm = await _dashboardService.GetDashboardAsync();
        return View("~/Views/Staff/Dashboard/Index.cshtml", vm);
    }

    // GET /staff/data
    [HttpGet]
    public async Task<IActionResult> Data()
    {
        var vm = await _dashboardService.GetDashboardAsync();

        if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            return RedirectToAction(nameof(Index));

        return PartialView("~/Views/Staff/Dashboard/_DashboardContent.cshtml", vm);
    }

    // GET /staff/dashboard/trend?period=week|month
    [HttpGet]
    public async Task<IActionResult> Trend(string period = "week")
    {
        var points = await _dashboardService.GetTrendAsync(period);
        return Json(points);
    }
}