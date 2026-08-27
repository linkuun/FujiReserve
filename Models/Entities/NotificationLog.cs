namespace FujiReserve.Web.Models.Entities;

public class NotificationLog
{
    public int LogId { get; set; }
    public int BookingId { get; set; }

    // "SMS" | "Email"
    public string Channel { get; set; } = string.Empty;

    // "Confirm" | "Remind"
    public string NotifType { get; set; } = string.Empty;

    public string Recipient { get; set; } = string.Empty;

    // "Sent" | "Failed" | "Pending"
    public string Status { get; set; } = "Pending";

    public string? ErrorMessage { get; set; }
    public DateTime SentAt { get; set; } = DateTime.Now;

    // Navigation
    public Booking Booking { get; set; } = null!;
}