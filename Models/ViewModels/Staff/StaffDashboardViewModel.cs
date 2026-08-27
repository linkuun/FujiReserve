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

    // ── Table status counters ──────────────────────────────
    public int TableAvailable   { get; set; }
    public int TableReserved    { get; set; }
    public int TableSeated      { get; set; }
    public int TableTotal       { get; set; }
    public int TableMaintenance { get; set; }

    // ── Upcoming bookings (next 2 hours) ───────────────────
    public List<UpcomingBookingDto> UpcomingBookings { get; set; } = [];

    // ── Today's date label ─────────────────────────────────
    public string TodayLabel =>
        DateTime.Today.ToString("dddd, dd/MM/yyyy");
}
