using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services;

public class StaffDashboardService : IStaffDashboardService
{
    private readonly FujiReserveDbContext _db;

    public StaffDashboardService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<StaffDashboardViewModel> GetDashboardAsync()
    {
        var today      = DateTime.Today;
        var tomorrow   = today.AddDays(1);
        var twoHrsLater = DateTime.Now.AddHours(2);

        // ── Today's bookings ──────────────────────────────
        var todayBookings = await _db.Bookings
            .Where(b => b.BookingTime >= today && b.BookingTime < tomorrow)
            .ToListAsync();

        // ── Table status ──────────────────────────────────
        var tables = await _db.Tables
            .Where(t => t.IsActive && t.Status != TableStatus.Maintenance)
            .ToListAsync();

        var maintenanceCount = await _db.Tables
            .CountAsync(t => t.IsActive && t.Status == TableStatus.Maintenance);

        // ── Upcoming bookings (tới +2h, kể cả đã trễ hẹn chưa bị No-show) ─
        var upcomingBookings = await _db.Bookings
            .Include(b => b.BookingTables)
                .ThenInclude(bt => bt.Table)
            .Where(b =>
                b.Status == BookingStatus.Confirmed &&
                b.BookingTime <= twoHrsLater)
            .OrderBy(b => b.BookingTime)
            .Take(10)
            .ToListAsync();

        var upcoming = upcomingBookings.Select(b => new UpcomingBookingDto
        {
            BookingId   = b.BookingId,
            GuestName   = b.GuestName,
            GuestPhone  = b.GuestPhone,
            BookingTime = b.BookingTime,
            PartySize   = b.PartySize,
            TableName   = string.Join(" + ", b.BookingTables
                                .OrderByDescending(bt => bt.IsPrimary)
                                .Select(bt => bt.Table.TableName)),
            Status      = b.Status.ToString(),
            Notes       = b.Notes ?? string.Empty
        }).ToList();

        return new StaffDashboardViewModel
        {
            TodayTotal      = todayBookings.Count,
            TodayConfirmed  = todayBookings.Count(b => b.Status == BookingStatus.Confirmed),
            TodaySeated     = todayBookings.Count(b => b.Status == BookingStatus.Seated),
            TodayCancelled  = todayBookings.Count(b => b.Status == BookingStatus.Cancelled),
            TodayNoShow     = todayBookings.Count(b => b.Status == BookingStatus.NoShow),
            TodayGuests     = todayBookings.Sum(b => b.PartySize),

            TableTotal       = tables.Count,
            TableAvailable   = tables.Count(t => t.Status == TableStatus.Available),
            TableReserved    = tables.Count(t => t.Status == TableStatus.Reserved),
            TableSeated      = tables.Count(t => t.Status == TableStatus.Seated),
            TableMaintenance = maintenanceCount,

            UpcomingBookings = upcoming
        };
    }
}