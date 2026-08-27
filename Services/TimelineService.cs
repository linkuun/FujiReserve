using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class TimelineService : ITimelineService
{
    private readonly FujiReserveDbContext _db;

    public TimelineService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<TimelineViewModel> GetTimelineAsync(DateOnly date)
    {
        var info = await _db.RestaurantInfos.FirstOrDefaultAsync(r => r.InfoId == 1);
        var openTime  = info?.OpenTime  ?? new TimeOnly(8, 0);
        var closeTime = info?.CloseTime ?? new TimeOnly(23, 0);

        // Trục thời gian thực tế của "1 ngày trên timeline" là
        // [date + openTime, date + closeTime] – KHÔNG phải [00:00, 23:59].
        // Đây là gốc quy chiếu duy nhất để tính LeftPercent/WidthPercent.
        var timelineStart = date.ToDateTime(openTime);
        var timelineEnd   = date.ToDateTime(closeTime);

        var bookings = await _db.Bookings
            .Include(b => b.BookingTables)
            .Where(b =>
                (b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.Seated ||
                 b.Status == BookingStatus.CheckedOut) &&
                b.BookingTime < timelineEnd &&
                b.EndTime     > timelineStart)
            .ToListAsync();

        var allTables = await _db.Tables
            .Where(t => t.IsActive)
            .OrderBy(t => t.Capacity)
            .ToListAsync();

        var totalMinutes = (timelineEnd - timelineStart).TotalMinutes;

        var now = DateTime.Now;
        var isToday = date == DateOnly.FromDateTime(DateTime.Today);

        var rows = allTables.Select(t =>
        {
            var tableBookings = bookings
                .Where(b => b.BookingTables.Any(bt => bt.TableId == t.TableId))
                .OrderBy(b => b.BookingTime)
                .ToList();

            var blocks = tableBookings.Select(b =>
            {
                // Cắt block theo đúng trục [timelineStart, timelineEnd]
                // (khung giờ mở cửa của NGÀY ĐANG XEM), không phải [00:00,23:59]
                // Booking đã checkout sớm hơn giờ dự kiến (EndTime gốc) thì phải
                // cắt block theo đúng CheckedOutAt thực tế, không kéo dài tới EndTime.
                var effectiveEnd = (b.Status == BookingStatus.CheckedOut && b.CheckedOutAt.HasValue)
                    ? b.CheckedOutAt.Value
                    : b.EndTime;

                var blockStart = b.BookingTime < timelineStart ? timelineStart : b.BookingTime;
                var blockEnd   = effectiveEnd  > timelineEnd   ? timelineEnd   : effectiveEnd;

                // Nếu sau khi cắt mà start >= end thì booking này không thực sự
                // nằm trong khung giờ mở cửa của ngày đang xem → bỏ qua
                if (blockStart >= blockEnd) return null;

                var startMinutesFromOpen = (blockStart - timelineStart).TotalMinutes;
                var durationMinutes      = (blockEnd   - blockStart).TotalMinutes;

                var leftPct  = totalMinutes > 0
                    ? Math.Clamp(startMinutesFromOpen / totalMinutes * 100, 0, 100)
                    : 0;
                var widthPct = totalMinutes > 0
                    ? Math.Clamp(durationMinutes / totalMinutes * 100, 0.5, 100 - leftPct)
                    : 0;

                return new TimelineBlockDto
                {
                    BookingId    = b.BookingId,
                    GuestName    = b.GuestName,
                    GuestPhone   = b.GuestPhone,
                    BookingTime  = b.BookingTime,
                    EndTime      = b.EndTime,
                    PartySize    = b.PartySize,
                    Status       = b.Status,
                    BookingType  = b.BookingType,
                    Notes        = b.Notes,
                    LeftPercent  = leftPct,
                    WidthPercent = widthPct
                };
            })
            .Where(b => b is not null)
            .Select(b => b!)
            .ToList();

            var currentBooking = isToday
                ? tableBookings.FirstOrDefault(b =>
                    b.Status != BookingStatus.CheckedOut &&
                    b.BookingTime <= now && b.EndTime > now)
                : null;

            return new TimelineRowDto
            {
                TableId          = t.TableId,
                TableName        = t.TableName,
                Capacity         = t.Capacity,
                Floor            = t.Floor,
                Blocks           = blocks,
                IsOccupiedNow    = currentBooking is not null,
                CurrentBookingId = currentBooking?.BookingId
            };
        }).ToList();

        var activeTables = allTables.Where(t => t.Status != TableStatus.Maintenance);

        return new TimelineViewModel
        {
            ViewDate       = date,
            OpenTime       = openTime,
            CloseTime      = closeTime,
            Floor1Rows     = rows.Where(r => r.Floor == 1).ToList(),
            Floor2Rows     = rows.Where(r => r.Floor == 2).ToList(),
            TotalTables    = activeTables.Count(),
            TotalAvailable = activeTables.Count(t => t.Status == TableStatus.Available),
            TotalReserved  = activeTables.Count(t => t.Status == TableStatus.Reserved),
            TotalSeated    = activeTables.Count(t => t.Status == TableStatus.Seated)
        };
    }

    public async Task<bool> IsTableOccupiedAtAsync(int tableId, DateTime checkTime)
    {
        return await _db.BookingTables
            .Where(bt => bt.TableId == tableId)
            .AnyAsync(bt =>
                (bt.Booking.Status == BookingStatus.Confirmed ||
                 bt.Booking.Status == BookingStatus.Seated) &&
                bt.Booking.BookingTime <= checkTime &&
                bt.Booking.EndTime     >  checkTime);
    }
}