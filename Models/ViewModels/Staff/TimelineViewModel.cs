using System.Globalization;
using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.ViewModels.Staff;

public class TimelineViewModel
{
    public DateOnly ViewDate   { get; set; }
    public TimeOnly OpenTime   { get; set; }
    public TimeOnly CloseTime  { get; set; }

    public List<TimelineRowDto> Floor1Rows { get; set; } = [];
    public List<TimelineRowDto> Floor2Rows { get; set; } = [];

    // ── Snapshot counters – trạng thái bàn TẠI THỜI ĐIỂM HIỆN TẠI ──
    // Chỉ có ý nghĩa khi ViewDate == hôm nay
    public int TotalAvailable { get; set; }
    public int TotalReserved  { get; set; }
    public int TotalSeated    { get; set; }
    public int TotalTables    { get; set; }

    // ── Vạch mốc thời gian – chỉ hiện khi xem đúng hôm nay ──
    public bool IsToday => ViewDate == DateOnly.FromDateTime(DateTime.Today);

    // Tổng số phút trong khung giờ mở cửa – dùng để tính % vị trí block
    public double TotalMinutes =>
        (CloseTime.ToTimeSpan() - OpenTime.ToTimeSpan()).TotalMinutes;

    // Vị trí vạch đỏ tính theo % chiều rộng (chỉ dùng khi IsToday)
    // Được tính ở client-side qua JS để luôn chính xác theo thời gian thực,
    // giá trị này chỉ là fallback lúc SSR ban đầu.
    public double NowPositionPercent
    {
        get
        {
            if (!IsToday) return 0;
            var now = TimeOnly.FromDateTime(DateTime.Now);
            if (now < OpenTime)  return 0;
            if (now > CloseTime) return 100;
            var elapsed = (now.ToTimeSpan() - OpenTime.ToTimeSpan()).TotalMinutes;
            return TotalMinutes > 0 ? elapsed / TotalMinutes * 100 : 0;
        }
    }
}

public class TimelineRowDto
{
    public int    TableId    { get; set; }
    public string TableName  { get; set; } = string.Empty;
    public int    Capacity   { get; set; }
    public int    Floor      { get; set; }

    public List<TimelineBlockDto> Blocks { get; set; } = [];

    // Trạng thái "ngay-bây-giờ" của bàn – dùng để quyết định
    // click vào hàng trống có mở Walk-in modal được không (BR-19)
    public bool IsOccupiedNow { get; set; }
    public int? CurrentBookingId { get; set; }
}

public class TimelineBlockDto
{
    public int          BookingId    { get; set; }
    public string       GuestName    { get; set; } = string.Empty;
    public string       GuestPhone   { get; set; } = string.Empty;
    public DateTime     BookingTime  { get; set; }
    public DateTime     EndTime      { get; set; }
    public int          PartySize    { get; set; }
    public BookingStatus Status      { get; set; }
    public BookingType   BookingType { get; set; }
    public string?       Notes       { get; set; }

    // ── Vị trí & độ rộng block trên trục (tính sẵn server-side, %) ──
    public double LeftPercent  { get; set; }
    public double WidthPercent { get; set; }

    public string LeftPercentCss  =>
        LeftPercent.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

    public string WidthPercentCss =>
    WidthPercent.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

    public string TimeRangeDisplay =>
        $"{BookingTime:HH:mm} – {EndTime:HH:mm}";

    public string StatusClass => Status switch
    {
        BookingStatus.Confirmed  => "block-confirmed",
        BookingStatus.Seated     => "block-seated",
        BookingStatus.CheckedOut => "block-checkedout",
        _                        => "block-confirmed"
    };

    public string TypeIcon => BookingType == BookingType.WalkIn
        ? "bi-person-walking" : "bi-globe2";
}