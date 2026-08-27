namespace FujiReserve.Web.Models.ViewModels.Manager;

public class ReportViewModel
{
    // ── Filter ─────────────────────────────────────────────
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate   { get; set; }

    // ── Summary KPIs ───────────────────────────────────────
    public int    TotalBookings  { get; set; }
    public int    TotalGuests    { get; set; }
    public int    TotalOnline    { get; set; }
    public int    TotalWalkIn    { get; set; }
    public int    TotalSeated    { get; set; }
    public int    TotalCheckedOut { get; set; }
    public int    TotalCancelled { get; set; }
    public int    TotalNoShow    { get; set; }
    public double NoShowRate     { get; set; }
    public double OccupancyRate  { get; set; }  // CheckedOut / Total %
    public double AvgPartySize   { get; set; }

    // ── Daily breakdown table ──────────────────────────────
    public List<DailyReportDto> DailyBreakdown { get; set; } = [];

    // ── Helpers ────────────────────────────────────────────
    public int DateRangeDays =>
        (int)(ToDate.ToDateTime(TimeOnly.MinValue) -
              FromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1;

    public string PeriodLabel =>
        FromDate == ToDate
            ? FromDate.ToString("dd/MM/yyyy")
            : $"{FromDate:dd/MM/yyyy} – {ToDate:dd/MM/yyyy}";

    // Chart max for bar scaling
    public int ChartMax =>
        DailyBreakdown.Any()
            ? Math.Max(DailyBreakdown.Max(d => d.Total), 1)
            : 1;
}

public class DailyReportDto
{
    public DateOnly Date        { get; set; }
    public int      Total       { get; set; }
    public int      Online      { get; set; }
    public int      WalkIn      { get; set; }
    public int      Seated      { get; set; }
    public int      Cancelled   { get; set; }
    public int      NoShow      { get; set; }
    public int      TotalGuests { get; set; }
    public double   NoShowRate  { get; set; }

    public string DateDisplay =>
        Date.ToString("dd/MM/yyyy");

    public string DayOfWeekDisplay =>
        Date.ToDateTime(TimeOnly.MinValue)
            .ToString("ddd");
}

public class ReportFilterViewModel
{
    public DateOnly FromDate { get; set; } =
        DateOnly.FromDateTime(DateTime.Today.AddDays(-6));

    public DateOnly ToDate { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);
}