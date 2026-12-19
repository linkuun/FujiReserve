using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FujiReserve.Web.Controllers.Staff;

[Authorize(Policy = "StaffOrManager")]
public class BookingManagementController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IRestaurantService _restaurantService;

    public BookingManagementController(IBookingService bookingService, IRestaurantService restaurantService)
    {
        _bookingService = bookingService;
        _restaurantService = restaurantService;
    }

    // GET /bookingmanagement/slots?date=yyyy-MM-dd
    // Danh sách khung giờ đặt được của một ngày (modal Tạo booking gọi khi đổi ngày).
    [HttpGet]
    public async Task<IActionResult> Slots(DateOnly date)
    {
        var info = await _restaurantService.GetInfoAsync();
        var slots = FujiReserve.Web.Helpers.SlotHelper.GenerateSlots(
            open:        info?.OpenTime  ?? new TimeOnly(8, 0),
            close:       info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate: date);

        return Json(slots.Select(s => s.ToString("HH:mm")));
    }

    // GET /bookingmanagement
    // Kanban board: Sắp tới / Đặt trước / Đang ngồi / No-show
    public async Task<IActionResult> Index(
        DateOnly? date   = null,
        string?   search = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var vm = await _bookingService.GetBookingBoardAsync(targetDate, search);
 
        ViewData["Title"] = "Danh sách booking";
        return View("~/Views/Staff/BookingManagement/Index.cshtml", vm);
    }
 
    // GET /bookingmanagement/data – AJAX refresh cho board
    [HttpGet]
    public async Task<IActionResult> Data(DateOnly? date = null, string? search = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var vm = await _bookingService.GetBookingBoardAsync(targetDate, search);
        return PartialView("~/Views/Staff/BookingManagement/_BoardColumns.cshtml", vm);
    }

    // GET /bookingmanagement/alltoday – trang riêng, gộp toàn bộ booking trong ngày
    public async Task<IActionResult> AllToday(DateOnly? date = null, string? search = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var vm = await _bookingService.GetBookingBoardAsync(targetDate, search);
        ViewData["Title"] = "Tổng danh sách booking";
        return View("~/Views/Staff/BookingManagement/AllToday.cshtml", vm);
    }

    // GET /bookingmanagement/create
    public async Task<IActionResult> Create(DateOnly? date = null, TimeOnly? slot = null, int partySize = 2)
    {
        var vm = await _bookingService.GetStaffCreateViewModelAsync(date, slot, partySize);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Staff/BookingManagement/_CreateFormPartial.cshtml", vm);

        ViewData["Title"] = "Tạo booking mới";
        return View("~/Views/Staff/BookingManagement/Create.cshtml", vm);
    }

    // POST /bookingmanagement/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            var reloaded = await _bookingService.GetStaffCreateViewModelAsync(
                vm.BookingDate, vm.BookingSlot, vm.PartySize);
            vm.AvailableSlots  = reloaded.AvailableSlots;
            vm.AvailableTables = reloaded.AvailableTables;

            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_CreateFormPartial.cshtml", vm);

            ViewData["Title"] = "Tạo booking mới";
            return View("~/Views/Staff/BookingManagement/Create.cshtml", vm);
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId    = int.TryParse(userIdStr, out var uid) ? uid : 1;

        try
        {
            var bookingId = await _bookingService.CreateStaffBookingAsync(vm, userId);

            if (isAjax) return Json(new { success = true, bookingId });

            TempData["Success"] = $"Đã tạo booking cho {vm.GuestName}.";
            return RedirectToAction("Detail", new { id = bookingId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var reloaded = await _bookingService.GetStaffCreateViewModelAsync(
                vm.BookingDate, vm.BookingSlot, vm.PartySize);
            vm.AvailableSlots  = reloaded.AvailableSlots;
            vm.AvailableTables = reloaded.AvailableTables;

            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_CreateFormPartial.cshtml", vm);

            ViewData["Title"] = "Tạo booking mới";
            return View("~/Views/Staff/BookingManagement/Create.cshtml", vm);
        }
    }
    // GET /bookingmanagement/detail/5 – chỉ phục vụ AJAX cho popup chi tiết
    public async Task<IActionResult> Detail(int id)
    {
        var vm = await _bookingService.GetBookingDetailAsync(id);
        if (vm is null) return NotFound();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Staff/BookingManagement/_DetailFormPartial.cshtml", vm);

        // Không còn trang full-page riêng cho chi tiết booking nữa –
        // truy cập trực tiếp URL này sẽ quay về danh sách booking.
        return RedirectToAction(nameof(Index));
    }

    // POST /bookingmanagement/seat/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seat(int id)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        try
        {
            await _bookingService.SeatAsync(id);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Đã seat khách cho booking #{id}.";
        }
        catch (Exception ex)
        {
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detail), new { id });
    }

    // POST /bookingmanagement/checkout/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int id)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        try
        {
            await _bookingService.CheckoutAsync(id);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Checkout thành công – bàn đã trả về Available.";
        }
        catch (Exception ex)
        {
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detail), new { id });
    }

    // POST /bookingmanagement/cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reason)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (string.IsNullOrWhiteSpace(reason))
        {
            if (isAjax) return Json(new { success = false, error = "Vui lòng nhập lý do huỷ." });
            TempData["Error"] = "Vui lòng nhập lý do huỷ.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        try
        {
            await _bookingService.CancelAsync(id, reason);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Đã huỷ booking #{id}.";
        }
        catch (Exception ex)
        {
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

        // GET /bookingmanagement/edit/5 – chỉ phục vụ AJAX cho popup chỉnh sửa
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _bookingService.GetEditViewModelAsync(id);
        if (vm is null) return NotFound();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Staff/BookingManagement/_EditFormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }

    // POST /bookingmanagement/edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookingEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_EditFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _bookingService.UpdateBookingAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = "Đã cập nhật booking thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_EditFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
    }

    // GET /bookingmanagement/extendtime/5 – chỉ phục vụ AJAX cho popup sửa giờ kết thúc
    public async Task<IActionResult> ExtendTime(int id)
    {
        var vm = await _bookingService.GetExtendTimeViewModelAsync(id);
        if (vm is null)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = false, error = "Không thể sửa giờ cho booking này." });
            TempData["Error"] = "Không thể sửa giờ cho booking này.";
            return RedirectToAction(nameof(Index));
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Staff/BookingManagement/_ExtendTimeFormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }
 
    // POST /bookingmanagement/extendtime/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExtendTime(ExtendTimeViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_ExtendTimeFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
 
        try
        {
            await _bookingService.ExtendTimeAsync(vm.BookingId, vm.NewEndTime);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = "Đã cập nhật giờ kết thúc booking.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            if (isAjax) return PartialView("~/Views/Staff/BookingManagement/_ExtendTimeFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
    }
}