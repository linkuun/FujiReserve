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
        var yesterday  = today.AddDays(-1);
        var twoHrsLater = DateTime.Now.AddHours(2);

        // ── Today bookings ─────────────────────────────────
        var todayBookings = await _db.Bookings
            .Where(b => b.BookingTime >= today && b.BookingTime < tomorrow)
            .ToListAsync();

        // ── Hôm qua (để so sánh xu hướng) ──────────────────
        var yesterdayTotal = await _db.Bookings
            .CountAsync(b => b.BookingTime >= yesterday && b.BookingTime < today);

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

        // ── Confirmed → Seated thành công ───────────────────
        // Chỉ tính khách ĐẶT BÀN ONLINE: walk-in được xếp bàn ngay (chưa từng "Xác nhận") nên không tính vào
        // tỷ lệ "đến đúng hẹn". Đã seated = đang ngồi + đã checkout (khách checkout không làm tỷ lệ tụt xuống).
        var todaySeatedCount = todayBookings.Count(b =>
            b.BookingType == BookingType.Online &&
            (b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut));
        var resolvedCount    = todaySeatedCount + noShowCount;
        var confirmedToSeatedRate = resolvedCount > 0
            ? Math.Round((double)todaySeatedCount / resolvedCount * 100, 0)
            : 100;

        var tableOccupied = tables.Count(t => t.Status != TableStatus.Available);
        var tableOccupiedPercent = tables.Count > 0
            ? Math.Round((double)tableOccupied / tables.Count * 100, 0)
            : 0;

        // ── Giờ cao điểm hôm nay (8h → 23h) ──────────────────
        var peakHours = new int[16];
        foreach (var b in todayBookings)
        {
            var hour = b.BookingTime.Hour;
            if (hour >= 8 && hour <= 23)
                peakHours[hour - 8]++;
        }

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

        // ── Bàn đang Seated sắp hết giờ (trong 30 phút tới) ─
        var endingSoonThreshold = DateTime.Now.AddMinutes(30);
        var endingSoonBookings = await _db.Bookings
            .Include(b => b.BookingTables)
                .ThenInclude(bt => bt.Table)
            .Where(b =>
                b.Status  == BookingStatus.Seated &&
                b.EndTime <= endingSoonThreshold &&
                b.EndTime >  DateTime.Now)
            .OrderBy(b => b.EndTime)
            .Take(8)
            .ToListAsync();

        var endingSoon = endingSoonBookings.Select(b => new EndingSoonDto
        {
            BookingId = b.BookingId,
            TableName = string.Join(" + ", b.BookingTables
                                .OrderByDescending(bt => bt.IsPrimary)
                                .Select(bt => bt.Table.TableName)),
            Capacity  = b.BookingTables.Sum(bt => bt.Table.Capacity),
            Floor     = b.BookingTables.Select(bt => bt.Table.Floor).FirstOrDefault(),
            EndTime   = b.EndTime
        }).ToList();

        return new ManagerDashboardViewModel
        {
            TodayTotal     = todayBookings.Count,
            TodayConfirmed = todayBookings.Count(b => b.Status == BookingStatus.Confirmed),
            TodaySeated    = todaySeatedCount,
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

            YesterdayTotal = yesterdayTotal,
            TrendPercent   = yesterdayTotal > 0
                ? Math.Round((todayBookings.Count - yesterdayTotal) / (double)yesterdayTotal * 100, 0)
                : null,
            ConfirmedToSeatedRate = confirmedToSeatedRate,
            TableOccupied         = tableOccupied,
            TableOccupiedPercent  = tableOccupiedPercent,

            UpcomingBookings = upcoming,
            EndingSoonTables = endingSoon,
            PeakHours        = peakHours
        };
    }

    public async Task<List<TrendPointDto>> GetTrendAsync(string period)
    {
        var points = new List<TrendPointDto>();

        if (period == "month")
        {
            // 30 ngày gần nhất
            var start = DateTime.Today.AddDays(-29);

            for (int i = 0; i < 30; i++)
            {
                var day    = start.AddDays(i);
                var dayEnd = day.AddDays(1);

                var dayBookings = await _db.Bookings
                    .Where(b => b.BookingTime >= day && b.BookingTime < dayEnd)
                    .ToListAsync();

                points.Add(new TrendPointDto
                {
                    Label        = $"{day.Day}/{day.Month}",
                    BookingCount = dayBookings.Count,
                    SeatedGuests = dayBookings
                        .Where(b => b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut)
                        .Sum(b => b.PartySize)
                });
            }
        }
        else if (period == "year")
        {
            // 12 tháng gần nhất
            var monthNames = new[] { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };
            var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-11);

            for (int i = 0; i < 12; i++)
            {
                var monthStart = start.AddMonths(i);
                var monthEnd   = monthStart.AddMonths(1);

                var monthBookings = await _db.Bookings
                    .Where(b => b.BookingTime >= monthStart && b.BookingTime < monthEnd)
                    .ToListAsync();

                points.Add(new TrendPointDto
                {
                    Label        = $"{monthNames[monthStart.Month - 1]}/{monthStart.Year % 100}",
                    BookingCount = monthBookings.Count,
                    SeatedGuests = monthBookings
                        .Where(b => b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut)
                        .Sum(b => b.PartySize)
                });
            }
        }
        else
        {
            var dayNames = new[] { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            var start = DateTime.Today.AddDays(-6);

            for (int i = 0; i < 7; i++)
            {
                var day    = start.AddDays(i);
                var dayEnd = day.AddDays(1);

                var dayBookings = await _db.Bookings
                    .Where(b => b.BookingTime >= day && b.BookingTime < dayEnd)
                    .ToListAsync();

                points.Add(new TrendPointDto
                {
                    Label        = dayNames[(int)day.DayOfWeek],
                    BookingCount = dayBookings.Count,
                    SeatedGuests = dayBookings
                        .Where(b => b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut)
                        .Sum(b => b.PartySize)
                });
            }
        }

        return points;
    }
}