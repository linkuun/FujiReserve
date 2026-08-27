namespace FujiReserve.Web.Models.Entities;

// Junction table cho BR-05: gộp bàn
// Một booking có thể chiếm nhiều bàn
public class BookingTable
{
    public int BookingTableId { get; set; }
    public int BookingId { get; set; }
    public int TableId { get; set; }

    // true = bàn chính (trùng với Booking.TableId)
    public bool IsPrimary { get; set; } = false;

    // Navigation
    public Booking Booking { get; set; } = null!;
    public Table Table { get; set; } = null!;
}