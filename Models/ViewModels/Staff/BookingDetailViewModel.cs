using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.ViewModels.Staff;

public class BookingDetailViewModel
{
    // ── Core info ──────────────────────────────────────────
    public int           BookingId       { get; set; }
    public string        GuestName       { get; set; } = string.Empty;
    public string        GuestPhone      { get; set; } = string.Empty;
    public string?       GuestEmail      { get; set; }
    public DateTime      BookingTime     { get; set; }
    public DateTime      EndTime         { get; set; }   // ← MỚI
    public int           PartySize       { get; set; }
    public BookingStatus Status          { get; set; }
    public BookingType   BookingType     { get; set; }
    public string?       Notes           { get; set; }
    public string?       CancelReason    { get; set; }
    public DateTime?     SeatedAt        { get; set; }
    public DateTime?     CheckedOutAt    { get; set; }
    public DateTime      CreatedAt       { get; set; }
    public string?       CreatedByName   { get; set; }

    // ── Table info ─────────────────────────────────────────
    public List<AssignedTableDto> AssignedTables { get; set; } = [];
    public bool IsMerged => AssignedTables.Count > 1;

    // ── Allowed actions ─────────────────────────────────────
    public bool CanSeat        => Status == BookingStatus.Confirmed && DateTime.Now >= BookingTime;
    public bool CanCheckout    => Status == BookingStatus.Seated;
    public bool CanCancel      => Status == BookingStatus.Confirmed;
    public bool CanEdit        => Status == BookingStatus.Confirmed;
    // MỚI: chỉ cho sửa EndTime khi Confirmed hoặc đã Seated
    public bool CanExtendTime  =>
        Status == BookingStatus.Confirmed || Status == BookingStatus.Seated;

    // ── Display helpers ────────────────────────────────────
    public string StatusDisplay => Status switch
    {
        BookingStatus.Confirmed  => "Đã xác nhận",
        BookingStatus.Seated     => "Đang ngồi",
        BookingStatus.CheckedOut => "Đã hoàn tất",
        BookingStatus.Cancelled  => "Đã huỷ",
        BookingStatus.NoShow     => "Không đến",
        _                        => Status.ToString()
    };

    public string BookingTypeDisplay =>
        BookingType == BookingType.WalkIn ? "Walk-in" : "Đặt online";

    public string TimeRangeDisplay =>
        $"{BookingTime:HH:mm} – {EndTime:HH:mm}, {BookingTime:dd/MM/yyyy}";

    public int DurationMinutes =>
        (int)(EndTime - BookingTime).TotalMinutes;
}

public class AssignedTableDto
{
    public int    TableId   { get; set; }
    public string TableName { get; set; } = string.Empty;
    public int    Capacity  { get; set; }
    public int    Floor     { get; set; }
    public bool   IsPrimary { get; set; }
}

public class BookingEditViewModel
{
    public int      BookingId   { get; set; }
    public string   GuestName   { get; set; } = string.Empty;
    public string   GuestPhone  { get; set; } = string.Empty;
    public string?  GuestEmail  { get; set; }
    public DateOnly BookingDate { get; set; }
    public TimeOnly BookingSlot { get; set; }
    public int      PartySize   { get; set; }
    public string?  Notes       { get; set; }
    public int      TableId     { get; set; }

    // Populate on GET
    public List<TableOptionDto> AvailableTables { get; set; } = [];
    public List<TimeOnly>       AvailableSlots  { get; set; } = [];
}

public class TableOptionDto
{
    public int    TableId   { get; set; }
    public string TableName { get; set; } = string.Empty;
    public int    Capacity  { get; set; }
    public int    Floor     { get; set; }
    public string Display   => $"{TableName} ({Capacity} chỗ · Tầng {Floor})";
}

public class BookingCreateViewModel
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập tên khách")]
    public string  GuestName  { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [System.ComponentModel.DataAnnotations.RegularExpression(
        @"^(0|\+84)[3-9][0-9]{8}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    public string  GuestPhone { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string? GuestEmail { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn ngày đặt")]
    public DateOnly BookingDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn giờ đặt")]
    public TimeOnly BookingSlot { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, 50, ErrorMessage = "Số khách không hợp lệ")]
    public int     PartySize   { get; set; } = 2;

    public string? Notes       { get; set; }

    // Populate on GET
    public List<TableOptionDto> AvailableTables { get; set; } = [];
    public List<TimeOnly>       AvailableSlots  { get; set; } = [];
}

// ── MỚI: ViewModel riêng cho form chỉnh sửa giờ kết thúc ──
public class ExtendTimeViewModel
{
    public int      BookingId          { get; set; }
    public string   GuestName          { get; set; } = string.Empty;
    public DateTime BookingTime        { get; set; }
    public DateTime CurrentEndTime     { get; set; }

    [System.ComponentModel.DataAnnotations.Required(
        ErrorMessage = "Vui lòng chọn giờ kết thúc mới")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Giờ kết thúc mới")]
    public TimeOnly NewEndTime { get; set; }
}