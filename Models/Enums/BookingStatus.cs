namespace FujiReserve.Web.Models.Enums;

public enum BookingStatus
{
    Confirmed,
    Seated,
    CheckedOut,   // Khách đã rời bàn (hết giờ ăn hoặc checkout thủ công)
    Cancelled,
    NoShow
}