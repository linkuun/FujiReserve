using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Staff;

[Authorize(Policy = "StaffOrManager")]
public class TimelineController : Controller
{
    private readonly ITimelineService _timelineService;

    public TimelineController(ITimelineService timelineService)
    {
        _timelineService = timelineService;
    }

    // GET /Timeline?date=2025-08-14
    public async Task<IActionResult> Index(string? date = null)
    {
        var viewDate = date is not null && DateOnly.TryParse(date, out var parsed)
            ? parsed
            : DateOnly.FromDateTime(DateTime.Today);

        var vm = await _timelineService.GetTimelineAsync(viewDate);

        ViewData["Title"] = "Sơ đồ bàn";
        return View("~/Views/Staff/Timeline/Index.cshtml", vm);
    }

    // GET /timeline/checkoccupied?tableId=5
    [HttpGet]
    public async Task<IActionResult> CheckOccupied(int tableId)
    {
        var occupied = await _timelineService.IsTableOccupiedAtAsync(tableId, DateTime.Now);
        return Json(new { occupied });
    }
}