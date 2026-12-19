using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Controllers;

/// <summary>
/// Số liệu nhỏ hiển thị trên thanh trên cùng (layout nội bộ): bàn trống, booking sắp tới, giờ mở/đóng cửa.
/// Truy cập: GET /topbar/stats (route mặc định). Được fuji-staff.js gọi mỗi 30 giây.
/// </summary>
[Authorize(Policy = "StaffOrManager")]
public class TopbarController : Controller
{
    private readonly FujiReserveDbContext _db;
    private readonly IRestaurantService _restaurantService;

    public TopbarController(FujiReserveDbContext db, IRestaurantService restaurantService)
    {
        _db = db;
        _restaurantService = restaurantService;
    }

    [HttpGet]
    public async Task<IActionResult> Stats()
    {
        // Cùng định nghĩa với Dashboard: bàn đang hoạt động & trống; booking Confirmed trong 2 giờ tới
        // (kể cả đã trễ hẹn mà chưa bị No-show).
        var twoHrsLater = DateTime.Now.AddHours(2);

        var tablesAvailable = await _db.Tables
            .CountAsync(t => t.IsActive && t.Status == TableStatus.Available);

        var upcomingCount = await _db.Bookings
            .CountAsync(b => b.Status == BookingStatus.Confirmed && b.BookingTime <= twoHrsLater);

        var info = await _restaurantService.GetInfoAsync();
        var open = info?.OpenTime ?? new TimeOnly(8, 0);
        var close = info?.CloseTime ?? new TimeOnly(23, 0);

        return Json(new
        {
            tablesAvailable,
            upcomingCount,
            openTime = open.ToString("HH:mm"),
            closeTime = close.ToString("HH:mm")
        });
    }
}
