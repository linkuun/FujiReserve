namespace FujiReserve.Web.Services.Interfaces;

public interface INotificationService
{
    /// <summary>
    /// UC-21: Gửi SMS + Email xác nhận ngay sau khi booking được tạo.
    /// </summary>
    Task SendBookingConfirmationAsync(
        int      bookingId,
        string   guestName,
        string   guestPhone,
        string?  guestEmail,
        DateTime bookingTime,
        int      partySize,
        string   tableNames);

    /// <summary>
    /// UC-22: Gửi SMS + Email nhắc nhở trước 3 tiếng.
    /// </summary>
    Task SendBookingReminderAsync(
        int      bookingId,
        string   guestName,
        string   guestPhone,
        string?  guestEmail,
        DateTime bookingTime,
        int      partySize,
        string   tableNames);
}