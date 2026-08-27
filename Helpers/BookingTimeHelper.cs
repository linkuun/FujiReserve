namespace FujiReserve.Web.Helpers;

/// <summary>
/// Helper tính toán thời gian booking: EndTime mặc định,
/// và kiểm tra chồng giờ (overlap) dùng EndTime thực tế
/// thay vì hard-code +2h.
/// </summary>
public static class BookingTimeHelper
{
    public const int DefaultDurationHours = 2;

    /// <summary>
    /// BR-02: EndTime mặc định = BookingTime + 2h khi tạo mới.
    /// </summary>
    public static DateTime GetDefaultEndTime(DateTime bookingTime) =>
        bookingTime.AddHours(DefaultDurationHours);

    /// <summary>
    /// Kiểm tra 2 khoảng thời gian [startA,endA) và [startB,endB) có giao nhau không.
    /// Dùng để validate chồng giờ khi tạo/sửa booking trên cùng 1 bàn.
    /// </summary>
    public static bool IsOverlapping(
        DateTime startA, DateTime endA,
        DateTime startB, DateTime endB) =>
        startA < endB && startB < endA;
}