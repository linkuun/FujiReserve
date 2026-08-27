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

    // ── No-show stats (today) ──────────────────────────────
    public int    TodayNoShow    { get; set; }
    public double NoShowRate     { get; set; }  // Percent

    public const double NoShowWarningThresholdPercent = 20;

    // ── 7-day chart data ───────────────────────────────────
    public List<DayChartDto> Last7Days { get; set; } = [];

    // ── Upcoming bookings (next 2h) ────────────────────────
    public List<UpcomingBookingDto> UpcomingBookings { get; set; } = [];

    // ── Helpers ────────────────────────────────────────────
    public string TodayLabel =>
        DateTime.Today.ToString("dddd, dd/MM/yyyy");

    public int ChartMaxValue =>
        Last7Days.Any()
            ? Math.Max(Last7Days.Max(d => d.Total), 1)
            : 1;
}

public class DayChartDto
{
    public string DayLabel  { get; set; } = string.Empty;  // "T2", "T3"...
    public string DateLabel { get; set; } = string.Empty;  // "15/06"
    public int    Total     { get; set; }
    public int    NoShow    { get; set; }
    public int    Guests    { get; set; }
    public bool   IsToday   { get; set; }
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