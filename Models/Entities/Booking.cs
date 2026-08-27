using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.Entities;

public class Booking
{
    public int BookingId { get; set; }

    // FK – Primary table (shortcut, tránh join mỗi lần)
    public int TableId { get; set; }

    // FK – Nullable: null = guest tự đặt online (BR-12)
    public int? CreatedByUserId { get; set; }

    public string GuestName { get; set; } = string.Empty;
    public string GuestPhone { get; set; } = string.Empty;
    public string? GuestEmail { get; set; }

    public DateTime BookingTime { get; set; }

    // BR-02: mặc định BookingTime + 2h khi tạo.
    // Chỉ Staff chỉnh sửa được tại Booking Detail khi khách
    // cần gia hạn/rút ngắn thời gian ngồi thực tế.
    public DateTime EndTime { get; set; }

    public int PartySize { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public BookingType BookingType { get; set; } = BookingType.Online;
    public string? Notes { get; set; }
    public string? CancelReason { get; set; }
    public DateTime? SeatedAt { get; set; }
    public DateTime? CheckedOutAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public Table Table { get; set; } = null!;
    public AppUser? CreatedByUser { get; set; }
    public ICollection<BookingTable> BookingTables { get; set; } = [];
    public ICollection<NotificationLog> NotificationLogs { get; set; } = [];
}