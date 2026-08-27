using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class ManagerDashboardService : IManagerDashboardService
{
    private readonly FujiReserveDbContext _db;

    public ManagerDashboardService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<ManagerDashboardViewModel> GetDashboardAsync()
    {
        var today      = DateTime.Today;
        var tomorrow   = today.AddDays(1);
        var twoHrsLater = DateTime.Now.AddHours(2);

        // ── Today bookings ─────────────────────────────────
        var todayBookings = await _db.Bookings
            .Where(b => b.BookingTime >= today && b.BookingTime < tomorrow)
            .ToListAsync();

        // ── Table counts ───────────────────────────────────
        var tables = await _db.Tables
            .Where(t => t.IsActive && t.Status != TableStatus.Maintenance)
            .ToListAsync();

        var maintenanceCount = await _db.Tables
            .CountAsync(t => t.IsActive && t.Status == TableStatus.Maintenance);

        // ── No-show rate ───────────────────────────────────
        var totalFinished = todayBookings.Count(b =>
            b.Status == BookingStatus.CheckedOut ||
            b.Status == BookingStatus.Cancelled  ||
            b.Status == BookingStatus.NoShow);

        var noShowCount = todayBookings.Count(b =>
            b.Status == BookingStatus.NoShow);

        var noShowRate = totalFinished > 0
            ? Math.Round((double)noShowCount / totalFinished * 100, 1)
            : 0.0;

        // ── 7-day chart ────────────────────────────────────
        var sevenDaysAgo = today.AddDays(-6);
        var rangeBookings = await _db.Bookings
            .Where(b => b.BookingTime >= sevenDaysAgo &&
                        b.BookingTime < tomorrow)
            .ToListAsync();

        var dayNames = new[] { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
        var last7Days = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var d    = sevenDaysAgo.AddDays(i);
                var dEnd = d.AddDays(1);
                var day  = rangeBookings
                    .Where(b => b.BookingTime >= d && b.BookingTime < dEnd)
                    .ToList();

                return new DayChartDto
                {
                    DayLabel  = dayNames[(int)d.DayOfWeek],
                    DateLabel = d.ToString("dd/MM"),
                    Total     = day.Count,
                    NoShow    = day.Count(b => b.Status == BookingStatus.NoShow),
                    Guests    = day.Sum(b => b.PartySize),
                    IsToday   = d == today
                };
            })
            .ToList();

        // ── Upcoming bookings ──────────────────────────────
        var upcomingBookings = await _db.Bookings
            .Include(b => b.BookingTables)
                .ThenInclude(bt => bt.Table)
            .Where(b =>
                b.Status      == BookingStatus.Confirmed &&
                b.BookingTime <= twoHrsLater)
            .OrderBy(b => b.BookingTime)
            .Take(8)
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
            Notes       = b.Notes ?? string.Empty
        }).ToList();

        return new ManagerDashboardViewModel
        {
            TodayTotal     = todayBookings.Count,
            TodayConfirmed = todayBookings.Count(b => b.Status == BookingStatus.Confirmed),
            TodaySeated    = todayBookings.Count(b => b.Status == BookingStatus.Seated),
            TodayCancelled = todayBookings.Count(b =>
                b.Status == BookingStatus.Cancelled ||
                b.Status == BookingStatus.NoShow),
            TodayWalkIn    = todayBookings.Count(b => b.BookingType == BookingType.WalkIn),
            TodayOnline    = todayBookings.Count(b => b.BookingType == BookingType.Online),
            TodayGuests    = todayBookings.Sum(b => b.PartySize),

            TableTotal     = tables.Count,
            TableAvailable = tables.Count(t => t.Status == TableStatus.Available),
            TableReserved  = tables.Count(t => t.Status == TableStatus.Reserved),
            TableSeated    = tables.Count(t => t.Status == TableStatus.Seated),
            TableMaintenance = maintenanceCount,

            TodayNoShow    = noShowCount,
            NoShowRate     = noShowRate,

            Last7Days        = last7Days,
            UpcomingBookings = upcoming
        };
    }
}