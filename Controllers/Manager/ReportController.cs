using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // GET /report
    public async Task<IActionResult> Index(
        DateOnly? from = null,
        DateOnly? to   = null)
    {
        var toDate   = to   ?? DateOnly.FromDateTime(DateTime.Today);
        var fromDate = from ?? toDate.AddDays(-6);

        // Guard: from không được sau to
        if (fromDate > toDate) fromDate = toDate;

        ViewData["Title"] = "Báo cáo";
        var vm = await _reportService.GetReportAsync(fromDate, toDate);
        return View("~/Views/Manager/Report/Index.cshtml", vm);
    }
}