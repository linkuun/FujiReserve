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

    public BookingManagementController(IBookingService bookingService)
    {
        _bookingService = bookingService;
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
            vm.AvailableSlots = reloaded.AvailableSlots;

            if (isAjax)
                return PartialView("~/Views/Staff/BookingManagement/_CreateFormPartial.cshtml", vm);

            ViewData["Title"] = "Tạo booking mới";
            return View("~/Views/Staff/BookingManagement/Create.cshtml", vm);
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId    = int.TryParse(userIdStr, out var uid) ? uid : 1;

        try
        {
            var bookingId = await _bookingService.CreateStaffBookingAsync(vm, userId);
            TempData["Success"] = $"Đã tạo booking cho {vm.GuestName}.";

            if (isAjax)
                return Json(new { success = true, redirectUrl = Url.Action("Detail", new { id = bookingId }) });

            return RedirectToAction("Detail", new { id = bookingId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var reloaded = await _bookingService.GetStaffCreateViewModelAsync(
                vm.BookingDate, vm.BookingSlot, vm.PartySize);
            vm.AvailableSlots = reloaded.AvailableSlots;

            if (isAjax)
                return PartialView("~/Views/Staff/BookingManagement/_CreateFormPartial.cshtml", vm);

            ViewData["Title"] = "Tạo booking mới";
            return View("~/Views/Staff/BookingManagement/Create.cshtml", vm);
        }
    }
    // GET /bookingmanagement/detail/5?returnUrl=/timeline
    public async Task<IActionResult> Detail(int id, string? returnUrl = null)
    {
        var vm = await _bookingService.GetBookingDetailAsync(id);
        if (vm is null) return NotFound();
 
        // Lưu URL nguồn để nút "Quay lại" đưa đúng về nơi user vừa đứng.
        // Chỉ chấp nhận local URL để tránh open-redirect.
        ViewData["ReturnUrl"] = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Action(nameof(Index));
 
        ViewData["Title"] = $"Booking #{id}";
        return View("~/Views/Staff/BookingManagement/Detail.cshtml", vm);
    }

    // POST /bookingmanagement/seat/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seat(int id)
    {
        try
        {
            await _bookingService.SeatAsync(id);
            TempData["Success"] = $"Đã seat khách cho booking #{id}.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detail), new { id });
    }

    // POST /bookingmanagement/checkout/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int id)
    {
        try
        {
            await _bookingService.CheckoutAsync(id);
            TempData["Success"] = $"Checkout thành công – bàn đã trả về Available.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detail), new { id });
    }

    // POST /bookingmanagement/cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            TempData["Error"] = "Vui lòng nhập lý do huỷ.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        try
        {
            await _bookingService.CancelAsync(id, reason);
            TempData["Success"] = $"Đã huỷ booking #{id}.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET /bookingmanagement/edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _bookingService.GetEditViewModelAsync(id);
        if (vm is null) return NotFound();

        ViewData["Title"] = $"Chỉnh sửa Booking #{id}";
        return View("~/Views/Staff/BookingManagement/Edit.cshtml", vm);
    }

    // POST /bookingmanagement/edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookingEditViewModel vm)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Staff/BookingManagement/Edit.cshtml", vm);

        try
        {
            await _bookingService.UpdateBookingAsync(vm);
            TempData["Success"] = "Đã cập nhật booking thành công.";
            return RedirectToAction(nameof(Detail), new { id = vm.BookingId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/Staff/BookingManagement/Edit.cshtml", vm);
        }
    }

    // GET /bookingmanagement/extendtime/5
    public async Task<IActionResult> ExtendTime(int id)
    {
        var vm = await _bookingService.GetExtendTimeViewModelAsync(id);
        if (vm is null)
        {
            TempData["Error"] = "Không thể sửa giờ cho booking này.";
            return RedirectToAction(nameof(Detail), new { id });
        }
 
        ViewData["Title"] = $"Sửa giờ kết thúc – #{id:D4}";
        return View("~/Views/Staff/BookingManagement/ExtendTime.cshtml", vm);
    }
 
    // POST /bookingmanagement/extendtime/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExtendTime(ExtendTimeViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Sửa giờ kết thúc";
            return View("~/Views/Staff/BookingManagement/ExtendTime.cshtml", vm);
        }
 
        try
        {
            await _bookingService.ExtendTimeAsync(vm.BookingId, vm.NewEndTime);
            TempData["Success"] = "Đã cập nhật giờ kết thúc booking.";
            return RedirectToAction(nameof(Detail), new { id = vm.BookingId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Sửa giờ kết thúc";
            return View("~/Views/Staff/BookingManagement/ExtendTime.cshtml", vm);
        }
    }
}