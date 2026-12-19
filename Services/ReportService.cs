using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class ReportService : IReportService
{
    private readonly FujiReserveDbContext _db;

    public ReportService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<ReportViewModel> GetReportAsync(DateOnly from, DateOnly to)
    {
        // Clamp: không cho range quá 90 ngày để tránh query nặng
        if ((to.ToDateTime(TimeOnly.MinValue) -
             from.ToDateTime(TimeOnly.MinValue)).TotalDays > 90)
            from = DateOnly.FromDateTime(to.ToDateTime(TimeOnly.MinValue).AddDays(-89));

        var fromDt = from.ToDateTime(TimeOnly.MinValue);
        var toDt   = to.ToDateTime(TimeOnly.MaxValue);

        var bookings = await _db.Bookings
            .Where(b => b.BookingTime >= fromDt && b.BookingTime <= toDt)
            .ToListAsync();

        // ── KPI summary ────────────────────────────────────
        var total      = bookings.Count;
        // "Đã seated" = booking đã được xếp bàn (khách đã ngồi vào bàn), tính cả khách online đã tới
        // và khách walk-in. Gồm cả booking ĐÃ checkout — nếu chỉ đếm Status == Seated thì ngày cũ luôn bằng 0.
        var seated     = bookings.Count(b =>
            b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut);
        var checkedOut = bookings.Count(b => b.Status == BookingStatus.CheckedOut);
        var cancelled  = bookings.Count(b => b.Status == BookingStatus.Cancelled);
        var noShow     = bookings.Count(b => b.Status == BookingStatus.NoShow);
        var online     = bookings.Count(b => b.BookingType == BookingType.Online);
        var walkIn     = bookings.Count(b => b.BookingType == BookingType.WalkIn);
        var guests     = bookings.Sum(b => b.PartySize);

        var finished  = checkedOut + cancelled + noShow;
        var noShowRate =
            finished > 0 ? Math.Round((double)noShow / finished * 100, 1) : 0.0;
        var occupancy =
            total > 0 ? Math.Round((double)checkedOut / total * 100, 1) : 0.0;
        var avgParty =
            total > 0 ? Math.Round((double)guests / total, 1) : 0.0;

        // ── Daily breakdown ────────────────────────────────
        int days = (int)(toDt - fromDt).TotalDays + 1;
        var daily = Enumerable.Range(0, days)
            .Select(i =>
            {
                var d    = from.AddDays(i);
                var dDt  = d.ToDateTime(TimeOnly.MinValue);
                var dEnd = dDt.AddDays(1);
                var day  = bookings
                    .Where(b => b.BookingTime >= dDt && b.BookingTime < dEnd)
                    .ToList();

                var dayTotal  = day.Count;
                var dayNoShow = day.Count(b => b.Status == BookingStatus.NoShow);
                var dayFinish = day.Count(b =>
                    b.Status == BookingStatus.CheckedOut ||
                    b.Status == BookingStatus.Cancelled  ||
                    b.Status == BookingStatus.NoShow);

                return new DailyReportDto
                {
                    Date        = d,
                    Total       = dayTotal,
                    Online      = day.Count(b => b.BookingType == BookingType.Online),
                    WalkIn      = day.Count(b => b.BookingType == BookingType.WalkIn),
                    Seated      = day.Count(b =>
                        b.Status == BookingStatus.Seated || b.Status == BookingStatus.CheckedOut),
                    Cancelled   = day.Count(b => b.Status == BookingStatus.Cancelled),
                    NoShow      = dayNoShow,
                    TotalGuests = day.Sum(b => b.PartySize),
                    NoShowRate  = dayFinish > 0
                        ? Math.Round((double)dayNoShow / dayFinish * 100, 1) : 0.0
                };
            })
            .ToList();

        return new ReportViewModel
        {
            FromDate       = from,
            ToDate         = to,
            TotalBookings  = total,
            TotalGuests    = guests,
            TotalOnline    = online,
            TotalWalkIn    = walkIn,
            TotalSeated    = seated,
            TotalCheckedOut = checkedOut,
            TotalCancelled = cancelled,
            TotalNoShow    = noShow,
            NoShowRate     = noShowRate,
            OccupancyRate  = occupancy,
            AvgPartySize   = avgParty,
            DailyBreakdown = daily
        };
    }
}