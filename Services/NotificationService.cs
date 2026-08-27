using FujiReserve.Web.Data;
using FujiReserve.Web.Models;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FujiReserve.Web.Services;

public class NotificationService : INotificationService
{
    private readonly FujiReserveDbContext        _db;
    private readonly NotificationOptions         _opts;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        FujiReserveDbContext           db,
        IOptions<NotificationOptions>  opts,
        ILogger<NotificationService>   logger)
    {
        _db     = db;
        _opts   = opts.Value;
        _logger = logger;
    }

    // ════════════════════════════════════════════
    // UC-21 – BOOKING CONFIRMATION
    // ════════════════════════════════════════════

    public async Task SendBookingConfirmationAsync(
        int      bookingId,
        string   guestName,
        string   guestPhone,
        string?  guestEmail,
        DateTime bookingTime,
        int      partySize,
        string   tableNames)
    {
        var timeStr = bookingTime.ToString("HH:mm dd/MM/yyyy");
        var smsBody =
            $"[Fuji Restaurant] Xin chao {guestName}! " +
            $"Dat ban #{bookingId:D6} da xac nhan. " +
            $"Gio: {timeStr}, {partySize} nguoi, Ban: {tableNames}. " +
            $"Vui long den dung gio. Cam on!";

        // SMS bắt buộc – BR-07
        await SendSmsAsync(bookingId, guestPhone, smsBody, "Confirm");

        // Email tùy chọn – BR-07
        if (!string.IsNullOrEmpty(guestEmail))
        {
            var subject = $"[Fuji Restaurant] Xác nhận đặt bàn #{bookingId:D6}";
            var body    = BuildConfirmEmailBody(
                bookingId, guestName, bookingTime, partySize, tableNames);
            await SendEmailAsync(bookingId, guestEmail, subject, body, "Confirm");
        }
    }

    // ════════════════════════════════════════════
    // UC-22 – BOOKING REMINDER
    // ════════════════════════════════════════════

    public async Task SendBookingReminderAsync(
        int      bookingId,
        string   guestName,
        string   guestPhone,
        string?  guestEmail,
        DateTime bookingTime,
        int      partySize,
        string   tableNames)
    {
        var timeStr = bookingTime.ToString("HH:mm");
        var smsBody =
            $"[Fuji Restaurant] Nhac nho: Ban co dat ban luc {timeStr} hom nay, " +
            $"{partySize} nguoi, Ban: {tableNames}. " +
            $"Chung toi dang cho ban!";

        await SendSmsAsync(bookingId, guestPhone, smsBody, "Remind");

        if (!string.IsNullOrEmpty(guestEmail))
        {
            var subject = $"[Fuji Restaurant] Nhắc nhở đặt bàn lúc {timeStr} hôm nay";
            var body    = BuildReminderEmailBody(
                bookingId, guestName, bookingTime, partySize, tableNames);
            await SendEmailAsync(bookingId, guestEmail, subject, body, "Remind");
        }
    }

    // ════════════════════════════════════════════
    // PRIVATE – SEND METHODS
    // ════════════════════════════════════════════

    private async Task SendSmsAsync(
        int    bookingId,
        string phone,
        string body,
        string notifType)
    {
        // Guard: tránh gửi duplicate
        var alreadySent = await _db.NotificationLogs
            .AnyAsync(n =>
                n.BookingId == bookingId &&
                n.NotifType == notifType &&
                n.Channel   == "SMS"     &&
                n.Status    == "Sent");

        if (alreadySent)
        {
            _logger.LogInformation(
                "[Notification] SMS {Type} #{Id} đã gửi trước đó – bỏ qua.",
                notifType, bookingId);
            return;
        }

        var log = new NotificationLog
        {
            BookingId = bookingId,
            Channel   = "SMS",
            NotifType = notifType,
            Recipient = phone,
            Status    = "Pending",
            SentAt    = DateTime.Now
        };
        _db.NotificationLogs.Add(log);
        await _db.SaveChangesAsync();

        try
        {
            await DispatchSmsAsync(phone, body);
            log.Status = "Sent";
            _logger.LogInformation(
                "[Notification] SMS {Type} #{Id} → {Phone} ✓",
                notifType, bookingId, MaskPhone(phone));
        }
        catch (Exception ex)
        {
            log.Status       = "Failed";
            log.ErrorMessage = ex.Message[..Math.Min(ex.Message.Length, 500)];
            _logger.LogError(
                "[Notification] SMS {Type} #{Id} → {Phone} FAILED: {Err}",
                notifType, bookingId, MaskPhone(phone), ex.Message);
        }

        await _db.SaveChangesAsync();
    }

    private async Task SendEmailAsync(
        int    bookingId,
        string email,
        string subject,
        string body,
        string notifType)
    {
        var alreadySent = await _db.NotificationLogs
            .AnyAsync(n =>
                n.BookingId == bookingId &&
                n.NotifType == notifType &&
                n.Channel   == "Email"   &&
                n.Status    == "Sent");

        if (alreadySent) return;

        var log = new NotificationLog
        {
            BookingId = bookingId,
            Channel   = "Email",
            NotifType = notifType,
            Recipient = email,
            Status    = "Pending",
            SentAt    = DateTime.Now
        };
        _db.NotificationLogs.Add(log);
        await _db.SaveChangesAsync();

        try
        {
            await DispatchEmailAsync(email, subject, body);
            log.Status = "Sent";
            _logger.LogInformation(
                "[Notification] Email {Type} #{Id} → {Email} ✓",
                notifType, bookingId, email);
        }
        catch (Exception ex)
        {
            log.Status       = "Failed";
            log.ErrorMessage = ex.Message[..Math.Min(ex.Message.Length, 500)];
            _logger.LogError(
                "[Notification] Email {Type} #{Id} → {Email} FAILED: {Err}",
                notifType, bookingId, email, ex.Message);
        }

        await _db.SaveChangesAsync();
    }

    // ════════════════════════════════════════════
    // PRIVATE – DISPATCH (Provider-agnostic)
    // ════════════════════════════════════════════

    private Task DispatchSmsAsync(string phone, string body)
    {
        // Provider: Mock – log ra console, không gửi thật
        // Để tích hợp provider thật (ESMS, Twilio):
        //   1. Thêm package NuGet tương ứng
        //   2. Thêm case dưới đây
        //   3. Cập nhật appsettings.json Provider = "ESMS"

        // switch (_opts.Provider.ToUpper())
        // {
        //     case "ESMS":
        //         return DispatchEsmsAsync(phone, body);
        //     case "TWILIO":
        //         return DispatchTwilioAsync(phone, body);
        // }

        if (_opts.LogToConsole)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                $"\n[MOCK SMS] ───────────────────────────");
            Console.WriteLine($"  To   : {MaskPhone(phone)}");
            Console.WriteLine($"  Body : {body}");
            Console.WriteLine($"────────────────────────────────────\n");
            Console.ResetColor();
        }
        return Task.CompletedTask;
    }

    private Task DispatchEmailAsync(string toEmail, string subject, string body)
    {
        if (_opts.LogToConsole)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(
                $"\n[MOCK EMAIL] ──────────────────────────");
            Console.WriteLine($"  To      : {toEmail}");
            Console.WriteLine($"  Subject : {subject}");
            Console.WriteLine($"  Body    : {body[..Math.Min(body.Length, 100)]}...");
            Console.WriteLine($"────────────────────────────────────\n");
            Console.ResetColor();
        }
        return Task.CompletedTask;
    }

    // ════════════════════════════════════════════
    // PRIVATE – HELPERS
    // ════════════════════════════════════════════

    private static string MaskPhone(string phone) =>
        phone.Length >= 7
            ? phone[..3] + "***" + phone[^3..]
            : phone;

    private static string BuildConfirmEmailBody(
        int      bookingId,
        string   guestName,
        DateTime bookingTime,
        int      partySize,
        string   tableNames) =>
        $"""
        Xin chào {guestName},

        Đặt bàn của bạn tại Fuji Restaurant đã được xác nhận!

        ─────────────────────────────────────
        Mã đặt bàn  : #{bookingId:D6}
        Ngày & giờ  : {bookingTime:HH:mm – dddd, dd/MM/yyyy}
        Số người    : {partySize} người
        Bàn         : {tableNames}
        ─────────────────────────────────────

        Lưu ý quan trọng:
        • Bàn được giữ trong 30 phút sau giờ hẹn.
        • Nếu cần thay đổi, vui lòng gọi trực tiếp cho nhà hàng.

        Chúng tôi rất mong được phục vụ bạn!

        Trân trọng,
        Fuji Restaurant
        """;

    private static string BuildReminderEmailBody(
        int      bookingId,
        string   guestName,
        DateTime bookingTime,
        int      partySize,
        string   tableNames) =>
        $"""
        Xin chào {guestName},

        Đây là email nhắc nhở đặt bàn của bạn tại Fuji Restaurant.

        ─────────────────────────────────────
        Mã đặt bàn  : #{bookingId:D6}
        Giờ ăn      : {bookingTime:HH:mm} hôm nay ({bookingTime:dd/MM/yyyy})
        Số người    : {partySize} người
        Bàn         : {tableNames}
        ─────────────────────────────────────

        Chúng tôi đang chờ đón bạn!

        Trân trọng,
        Fuji Restaurant
        """;
}