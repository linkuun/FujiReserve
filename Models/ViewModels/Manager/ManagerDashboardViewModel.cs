namespace FujiReserve.Web.Models.ViewModels.Manager;

public class ManagerDashboardViewModel
{
    // ── Today summary ──────────────────────────────────────
    public int TodayTotal      { get; set; }
    public int TodayConfirmed  { get; set; }
    public int TodaySeated     { get; set; }
    public int TodayCancelled  { get; set; }
    public int TodayWalkIn     { get; set; }
    public int TodayOnline     { get; set; }
    public int TodayGuests     { get; set; }   // Sum of PartySize

    // ── Table status ───────────────────────────────────────
    public int TableAvailable  { get; set; }
    public int TableReserved   { get; set; }
    public int TableSeated     { get; set; }
    public int TableTotal      { get; set; }
    public int TableMaintenance { get; set; }

    // ── So sánh hôm qua & tỷ lệ (dùng cho 4 KPI card) ───────
    public int     YesterdayTotal        { get; set; }
    public double? TrendPercent          { get; set; }
    public double  ConfirmedToSeatedRate { get; set; }
    public int     TableOccupied         { get; set; }
    public double  TableOccupiedPercent  { get; set; }

    // ── No-show stats (today) ──────────────────────────────
    public int    TodayNoShow    { get; set; }
    public double NoShowRate     { get; set; }  // Percent

    public const double NoShowWarningThresholdPercent = 20;

    // ── Upcoming bookings (next 2h) ────────────────────────
    public List<UpcomingBookingDto> UpcomingBookings { get; set; } = [];

    // ── Bàn đang Seated sắp hết giờ (trong 30 phút tới) ────
    public List<EndingSoonDto> EndingSoonTables { get; set; } = [];

    // ── Giờ cao điểm hôm nay (8h → 23h, 16 khung giờ) ──────
    public int[] PeakHours { get; set; } = new int[16];

    // ── Helpers ────────────────────────────────────────────
    public string TodayLabel =>
        DateTime.Today.ToString("dddd, dd/MM/yyyy");
}

// Reuse từ Staff
public class UpcomingBookingDto
{
    public int      BookingId   { get; set; }
    public string   GuestName   { get; set; } = string.Empty;
    public string   GuestPhone  { get; set; } = string.Empty;
    public DateTime BookingTime { get; set; }
    public int      PartySize   { get; set; }
    public string   TableName   { get; set; } = string.Empty;
    public string   Notes       { get; set; } = string.Empty;
    public string   Status      { get; set; } = string.Empty;   // ← thêm dòng này

    public string TimeDisplay => BookingTime.ToString("HH:mm");

    public bool IsOverdue => DateTime.Now > BookingTime;

    public string MinutesUntil
    {
        get
        {
            var diff = (int)(BookingTime - DateTime.Now).TotalMinutes;
            if (diff < 0)   return $"Trễ hẹn {-diff} phút";
            if (diff == 0)  return "Đến giờ";
            if (diff < 60)  return $"{diff} phút nữa";
            return $"{diff / 60}h{diff % 60:00} nữa";
        }
    }
}

// Bàn (booking đang Seated) sắp hết giờ dùng
public class EndingSoonDto
{
    public int      BookingId { get; set; }
    public string   TableName { get; set; } = string.Empty;
    public int      Capacity  { get; set; }
    public int      Floor     { get; set; }
    public DateTime EndTime   { get; set; }

    public int MinutesLeft => Math.Max(0, (int)(EndTime - DateTime.Now).TotalMinutes);

    public string MinutesLeftDisplay =>
        MinutesLeft < 60 ? $"~{MinutesLeft} phút" : $"~{MinutesLeft / 60}h{MinutesLeft % 60:00}";
}

// Một điểm dữ liệu trên biểu đồ xu hướng (theo Tuần hoặc Tháng)
public class TrendPointDto
{
    public string Label        { get; set; } = string.Empty;
    public int    BookingCount { get; set; }
    public int    SeatedGuests { get; set; }
}