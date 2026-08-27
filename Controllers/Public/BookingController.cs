using FujiReserve.Web.Helpers;
using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Public;

public class BookingController : Controller
{
    private readonly IBookingService    _bookingService;
    private readonly IRestaurantService _restaurantService;

    public BookingController(
        IBookingService    bookingService,
        IRestaurantService restaurantService)
    {
        _bookingService    = bookingService;
        _restaurantService = restaurantService;
    }

    // GET /booking/create
    public async Task<IActionResult> Create()
    {
        var info  = await _restaurantService.GetInfoAsync();
        var today = DateOnly.FromDateTime(DateTime.Today);

        var slots = SlotHelper.GenerateSlots(
            open:          info?.OpenTime  ?? new TimeOnly(8, 0),
            close:         info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate:   today);

        var vm = new BookingFormViewModel
        {
            BookingDate    = today,
            AvailableSlots = slots,
            BookingSlot    = slots.FirstOrDefault()
        };

        return View(vm);
    }

    // POST /booking/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingFormViewModel vm)
    {
        // Re-populate slots trước khi validate
        // (slots không được bind từ form)
        var info = await _restaurantService.GetInfoAsync();
        vm.AvailableSlots = SlotHelper.GenerateSlots(
            open:        info?.OpenTime  ?? new TimeOnly(8, 0),
            close:       info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate: vm.BookingDate);

        if (!ModelState.IsValid)
            return View(vm);

        // Validate slot hợp lệ – BR-13
        if (!vm.AvailableSlots.Contains(vm.BookingSlot))
        {
            ModelState.AddModelError(nameof(vm.BookingSlot),
                "Khung giờ không hợp lệ. Vui lòng chọn lại.");
            return View(vm);
        }

        try
        {
            var bookingId = await _bookingService.CreateOnlineBookingAsync(vm);
            return RedirectToAction(nameof(Confirmation), new { id = bookingId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    // GET /booking/slots?date=2025-06-01&partySize=4
    // AJAX endpoint – trả về slots còn trống theo ngày
    [HttpGet]
    public async Task<IActionResult> Slots(DateOnly date, int partySize = 2)
    {
        var info = await _restaurantService.GetInfoAsync();

        var allSlots = SlotHelper.GenerateSlots(
            open:        info?.OpenTime  ?? new TimeOnly(8, 0),
            close:       info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate: date);

        // Lọc thêm slot nào còn bàn trống
        var availableSlots = new List<string>();
        foreach (var slot in allSlots)
        {
            var dt     = date.ToDateTime(slot);
            var tables = await _bookingService.GetAvailableTablesAsync(dt, partySize);
            var hasSeat = TableSuggestionHelper.Suggest(tables, partySize) is not null;
            if (hasSeat)
                availableSlots.Add(slot.ToString("HH:mm"));
        }

        return Json(availableSlots);
    }

    // GET /booking/confirmation/5
    public async Task<IActionResult> Confirmation(int id)
    {
        var vm = await _bookingService.GetConfirmationAsync(id);
        if (vm is null)
            return NotFound();

        return View(vm);
    }
}