using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.BackgroundJobs;

/// <summary>
/// IHostedService chạy ngầm, cứ mỗi 5 phút thực hiện:
///   1. NoShowCancelJob   – UC-23: auto-cancel booking no-show
///   2. ReminderJob       – UC-22: gửi SMS/Email nhắc nhở trước 3h
///   3. AutoCheckoutJob   – tự động checkout khi Staff quên,
///      15 phút sau EndTime dự kiến
/// </summary>
public class BookingJobService : BackgroundService
{
    private readonly IServiceScopeFactory           _scopeFactory;
    private readonly ILogger<BookingJobService>      _logger;
    private readonly TimeSpan                        _interval = TimeSpan.FromMinutes(5);

    public BookingJobService(
        IServiceScopeFactory      scopeFactory,
        ILogger<BookingJobService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger       = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "[JobService] BookingJobService started. Running every {Min} minutes.",
            _interval.TotalMinutes);

        // Chạy lần đầu ngay khi startup (sau 15 giây để app kịp khởi động)
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "[JobService] Running jobs at {Time}", DateTime.Now.ToString("HH:mm:ss"));

            try
            {
                await RunJobsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                // Job không được crash toàn bộ app
                _logger.LogError(ex,
                    "[JobService] Unhandled exception in job cycle.");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        _logger.LogInformation("[JobService] BookingJobService stopped.");
    }

    private async Task RunJobsAsync(CancellationToken ct)
    {
        // Mỗi job cycle cần scope riêng vì DbContext là Scoped
        await using var scope = _scopeFactory.CreateAsyncScope();

        var db           = scope.ServiceProvider
                               .GetRequiredService<FujiReserveDbContext>();
        var notification = scope.ServiceProvider
                               .GetRequiredService<INotificationService>();
        var bookingService = scope.ServiceProvider
                               .GetRequiredService<IBookingService>();

        await RunNoShowCancelJobAsync(db, ct);
        await RunReminderJobAsync(db, notification, ct);
        await RunAutoCheckoutJobAsync(db, ct);
        await RunTableStatusSyncJobAsync(db, bookingService, ct);
    }

    // ════════════════════════════════════════════
    // JOB 1 – NO-SHOW AUTO-CANCEL (UC-23, BR-03)
    // ════════════════════════════════════════════

    private async Task RunNoShowCancelJobAsync(
        FujiReserveDbContext db,
        CancellationToken    ct)
    {
        var cutoff = DateTime.Now.AddMinutes(-30);

        var noShows = await db.Bookings
            .Include(b => b.BookingTables)
            .Where(b =>
                b.Status      == BookingStatus.Confirmed &&
                b.BookingTime <= cutoff)
            .ToListAsync(ct);

        if (!noShows.Any()) return;

        _logger.LogInformation(
            "[NoShowJob] Found {Count} no-show booking(s) to cancel.",
            noShows.Count);

        var tableIds = noShows
            .SelectMany(b => b.BookingTables.Select(bt => bt.TableId))
            .Distinct()
            .ToList();

        foreach (var booking in noShows)
        {
            booking.Status       = BookingStatus.NoShow;
            booking.CancelReason = "Tự động huỷ – khách không đến sau 30 phút.";

            _logger.LogInformation(
                "[NoShowJob] Cancelled booking #{Id} – {Guest} ({Time})",
                booking.BookingId,
                booking.GuestName,
                booking.BookingTime.ToString("HH:mm dd/MM"));
        }

        await db.SaveChangesAsync(ct);

        // Không set thẳng Available ở đây nữa — JOB 4 (chạy ngay sau trong
        // cùng chu kỳ) sẽ tính lại đúng, có tính tới việc bàn này có thể
        // còn giữ chỗ cho 1 booking Confirmed khác hay không.
        _logger.LogInformation(
            "[NoShowJob] {Count} table(s) sẽ được đồng bộ lại ở Job 4.",
            tableIds.Count);
    }

    // ════════════════════════════════════════════
    // JOB 2 – REMINDER (UC-22, BR-08)
    // ════════════════════════════════════════════

    private async Task RunReminderJobAsync(
        FujiReserveDbContext  db,
        INotificationService  notification,
        CancellationToken     ct)
    {
        var windowStart = DateTime.Now.AddHours(3).AddMinutes(-5);
        var windowEnd   = DateTime.Now.AddHours(3).AddMinutes(5);

        var bookings = await db.Bookings
            .Include(b => b.BookingTables)
                .ThenInclude(bt => bt.Table)
            .Where(b =>
                b.Status      == BookingStatus.Confirmed &&
                b.BookingTime >= windowStart             &&
                b.BookingTime <= windowEnd)
            .ToListAsync(ct);

        if (!bookings.Any()) return;

        _logger.LogInformation(
            "[ReminderJob] Found {Count} booking(s) to remind.",
            bookings.Count);

        foreach (var booking in bookings)
        {
            var tableNames = string.Join(" + ",
                booking.BookingTables
                    .OrderByDescending(bt => bt.IsPrimary)
                    .Select(bt => bt.Table.TableName));

            try
            {
                await notification.SendBookingReminderAsync(
                    bookingId:   booking.BookingId,
                    guestName:   booking.GuestName,
                    guestPhone:  booking.GuestPhone,
                    guestEmail:  booking.GuestEmail,
                    bookingTime: booking.BookingTime,
                    partySize:   booking.PartySize,
                    tableNames:  tableNames);

                _logger.LogInformation(
                    "[ReminderJob] Reminder sent for #{Id} – {Guest}",
                    booking.BookingId, booking.GuestName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ReminderJob] Failed to send reminder for #{Id}",
                    booking.BookingId);
            }
        }
    }

    // ════════════════════════════════════════════
    // JOB 3 – AUTO CHECKOUT (khách quá giờ mà Staff quên checkout)
    // ════════════════════════════════════════════

    private async Task RunAutoCheckoutJobAsync(
        FujiReserveDbContext db,
        CancellationToken    ct)
    {
        // Buffer 15 phút sau EndTime dự kiến mới tự động checkout
        var cutoff = DateTime.Now.AddMinutes(-15);

        var overdue = await db.Bookings
            .Include(b => b.BookingTables)
            .Where(b =>
                b.Status  == BookingStatus.Seated &&
                b.EndTime <= cutoff)
            .ToListAsync(ct);

        if (!overdue.Any()) return;

        _logger.LogInformation(
            "[AutoCheckoutJob] Found {Count} overdue booking(s) to auto-checkout.",
            overdue.Count);

        var tableIds = overdue
            .SelectMany(b => b.BookingTables.Select(bt => bt.TableId))
            .Distinct()
            .ToList();

        foreach (var booking in overdue)
        {
            booking.Status       = BookingStatus.CheckedOut;
            booking.CheckedOutAt = booking.EndTime;

            _logger.LogInformation(
                "[AutoCheckoutJob] Auto-checked-out booking #{Id} – {Guest} " +
                "(EndTime dự kiến: {EndTime})",
                booking.BookingId,
                booking.GuestName,
                booking.EndTime.ToString("HH:mm dd/MM"));
        }

        await db.SaveChangesAsync(ct);

        // Không set thẳng Available ở đây nữa — JOB 4 (chạy ngay sau trong
        // cùng chu kỳ) sẽ tính lại đúng.
        _logger.LogInformation(
            "[AutoCheckoutJob] {TableCount} table(s) sẽ được đồng bộ lại ở Job 4.",
            tableIds.Count);
    }

    // ════════════════════════════════════════════
    // JOB 4 – ĐỒNG BỘ TABLE STATUS (fix audit bug #2/#3/#4)
    // ════════════════════════════════════════════
    // Quét lại toàn bộ bàn (không phải Maintenance) mỗi chu kỳ 5 phút.
    // Vừa dọn hậu quả của Job 1/3 (bàn được giải phóng đúng, không đè lên
    // booking khác đang giữ chỗ), vừa tự động chuyển Available → Reserved
    // khi 1 booking Confirmed đã "sắp tới" (≤ 2 tiếng) mà chưa có sự kiện
    // nào khác kích hoạt tính lại. Chỉ 32 bàn nên chi phí không đáng kể.
    private async Task RunTableStatusSyncJobAsync(
        FujiReserveDbContext db,
        IBookingService       bookingService,
        CancellationToken     ct)
    {
        var tableIds = await db.Tables
            .Where(t => t.IsActive && t.Status != TableStatus.Maintenance)
            .Select(t => t.TableId)
            .ToListAsync(ct);

        if (tableIds.Count == 0) return;

        await bookingService.RefreshTableStatusAsync(tableIds);
    }
}