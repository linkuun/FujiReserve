using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FujiReserve.Web.Controllers.Staff;

[Authorize(Policy = "StaffOrManager")]
public class WalkInController : Controller
{
    private readonly IBookingService _bookingService;

    public WalkInController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // GET /walkin?tableId=5&hour=14&minute=30
    // hour/minute không truyền → mặc định giờ hiện tại
    public async Task<IActionResult> Index(
        int  tableId,
        int? hour   = null,
        int? minute = null)
    {
        var bookingTime = hour.HasValue && minute.HasValue
            ? DateTime.Today.AddHours(hour.Value).AddMinutes(minute.Value)
            : DateTime.Now;

        var table = await _bookingService.GetAvailableTablesAsync(bookingTime, 1);
        var target = table.FirstOrDefault(t => t.TableId == tableId);

        if (target is null)
        {
            TempData["Error"] = "Bàn này không còn trống vào thời điểm đã chọn.";
            return RedirectToAction("Index", "Timeline");
        }

        var vm = new WalkInViewModel
        {
            TableId       = target.TableId,
            TableName     = target.TableName,
            TableCapacity = target.Capacity,
            Floor         = target.Floor,
            BookingTime   = bookingTime,
            PartySize     = 1
        };

        ViewData["Title"] = "Nhận khách walk-in";
        return View("~/Views/Staff/WalkIn/Index.cshtml", vm);
    }

    // POST /walkin/assign
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(WalkInViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Nhận khách walk-in";
            return View("~/Views/Staff/WalkIn/Index.cshtml", vm);
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId    = int.TryParse(userIdStr, out var uid) ? uid : 1;

        try
        {
            var bookingId = await _bookingService.AssignWalkInAsync(vm, userId);
            TempData["Success"] =
                $"Đã xếp bàn {vm.TableName} cho {vm.PartySize} khách walk-in.";
            return RedirectToAction("Detail", "BookingManagement",
                new { id = bookingId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Nhận khách walk-in";
            return View("~/Views/Staff/WalkIn/Index.cshtml", vm);
        }
    }
}