using FujiReserve.Web.Models.DTOs;
using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Models.ViewModels.Staff;

public class StaffDashboardViewModel
{
    // ── Stat counters ──────────────────────────────────────
    public int TodayTotal       { get; set; }
    public int TodayConfirmed   { get; set; }
    public int TodaySeated      { get; set; }
    public int TodayCancelled   { get; set; }
    public int TodayNoShow      { get; set; }
    public int TodayGuests      { get; set; }

    // ── So sánh hôm qua & tỷ lệ (dùng cho 4 KPI card) ───────
    public int     YesterdayTotal         { get; set; }
    public double? TrendPercent           { get; set; }
    public double  ConfirmedToSeatedRate  { get; set; }
    public double  NoShowRate             { get; set; }

    // ── Table status counters ──────────────────────────────
    public int TableAvailable   { get; set; }
    public int TableReserved    { get; set; }
    public int TableSeated      { get; set; }
    public int TableTotal       { get; set; }
    public int TableMaintenance { get; set; }
    public int TableOccupied         { get; set; }
    public double TableOccupiedPercent { get; set; }

    // ── Upcoming bookings (next 2 hours) ───────────────────
    public List<UpcomingBookingDto> UpcomingBookings { get; set; } = [];

    // ── Bàn đang Seated sắp hết giờ (trong 30 phút tới) ────
    public List<EndingSoonDto> EndingSoonTables { get; set; } = [];

    // ── Giờ cao điểm hôm nay (8h → 23h, 16 khung giờ) ──────
    public int[] PeakHours { get; set; } = new int[16];

    // ── Today's date label ─────────────────────────────────
    public string TodayLabel =>
        DateTime.Today.ToString("dddd, dd/MM/yyyy");
}