using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.ViewModels.Staff;

public class BookingListViewModel
{
    // ── Filter params ──────────────────────────────────────
    public DateOnly        Date         { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string?         StatusFilter { get; set; }
    public string?         SearchTerm   { get; set; }

    // ── Results ────────────────────────────────────────────
    public List<BookingRowDto> Bookings   { get; set; } = [];
    public int                 TotalCount { get; set; }

    // ── Helpers ────────────────────────────────────────────
    public bool HasFilter =>
        !string.IsNullOrEmpty(StatusFilter) ||
        !string.IsNullOrEmpty(SearchTerm);
}

public class BookingRowDto
{
    public int          BookingId    { get; set; }
    public string       GuestName    { get; set; } = string.Empty;
    public string       GuestPhone   { get; set; } = string.Empty;
    public DateTime     BookingTime  { get; set; }
    public int          PartySize    { get; set; }
    public string       TableName    { get; set; } = string.Empty;
    public BookingStatus Status      { get; set; }
    public BookingType  BookingType  { get; set; }
    public string?      Notes        { get; set; }
    public DateTime     CreatedAt    { get; set; }

    public string TimeDisplay  => BookingTime.ToString("HH:mm");
    public string DateDisplay  => BookingTime.ToString("dd/MM/yyyy");
    public bool   IsLate       =>
        Status == BookingStatus.Confirmed &&
        BookingTime.AddMinutes(30) < DateTime.Now;
}