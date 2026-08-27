using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.ViewModels.Staff;

public class BookingBoardViewModel
{
    public DateOnly Date       { get; set; }
    public string?  SearchTerm { get; set; }

    public List<BookingCardDto> Upcoming    { get; set; } = []; // Sắp tới – trong 2h
    public List<BookingCardDto> PreOrdered  { get; set; } = []; // Đặt trước – sau 2h
    public List<BookingCardDto> Seated      { get; set; } = []; // Đang ngồi
    public List<BookingCardDto> CheckedOut  { get; set; } = []; // Đã checkout
    public List<BookingCardDto> NoShow      { get; set; } = []; // No-show
    public List<BookingCardDto> Cancelled   { get; set; } = []; // Đã huỷ

    public int TotalCount =>
        Upcoming.Count + PreOrdered.Count + Seated.Count +
        CheckedOut.Count + NoShow.Count + Cancelled.Count;
}

public class BookingCardDto
{
    public int          BookingId   { get; set; }
    public string       GuestName   { get; set; } = string.Empty;
    public string       GuestPhone  { get; set; } = string.Empty;
    public DateTime     BookingTime { get; set; }
    public DateTime     EndTime     { get; set; }
    public int          PartySize   { get; set; }
    public string       TableName   { get; set; } = string.Empty;
    public BookingStatus Status     { get; set; }
    public BookingType   BookingType{ get; set; }
    public string?       Notes      { get; set; }
    public DateTime?     SeatedAt   { get; set; }
    public string?       CancelReason { get; set; }

    public string TimeDisplay => BookingTime.ToString("HH:mm");

    public bool IsWalkIn => BookingType == BookingType.WalkIn;

    // Dùng cho chấm màu trạng thái bên trái card (giống ảnh mẫu)
    public string DotColorClass => Status switch
    {
        BookingStatus.Confirmed  => "bc-dot-blue",
        BookingStatus.Seated     => "bc-dot-amber",
        BookingStatus.CheckedOut => "bc-dot-green",
        BookingStatus.NoShow     => "bc-dot-gray",
        BookingStatus.Cancelled  => "bc-dot-red",
        _                        => "bc-dot-gray"
    };

    public string DurationBadgeClass => Status switch
    {
        BookingStatus.Confirmed  => IsOverdue ? "bc-duration-red" : "bc-duration-blue",
        BookingStatus.Seated     => "bc-duration-amber",
        BookingStatus.CheckedOut => "bc-duration-green",
        BookingStatus.NoShow     => "bc-duration-gray",
        BookingStatus.Cancelled  => "bc-duration-red",
        _                        => "bc-duration-gray"
    };

    public bool IsOverdue => DateTime.Now > BookingTime && Status == BookingStatus.Confirmed;

    public string MinutesUntilDisplay
    {
        get
        {
            var diff = (int)(BookingTime - DateTime.Now).TotalMinutes;
            if (Status == BookingStatus.Seated)
            {
                var from = SeatedAt ?? BookingTime;
                var seatedMin = (int)(DateTime.Now - from).TotalMinutes;
                return seatedMin >= 0 ? $"Đã ngồi {seatedMin} phút" : "";
            }
            if (Status == BookingStatus.CheckedOut)
                return "Đã hoàn tất";
            if (Status == BookingStatus.Cancelled)
                return "Đã huỷ";
            if (diff <= 0)  return "Đến giờ";
            if (diff < 60)  return $"{diff} phút nữa";
            return $"{diff / 60}h{diff % 60:00} nữa";
        }
    }
}