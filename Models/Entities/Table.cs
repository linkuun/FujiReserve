using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.Entities;

public class Table
{
    public int TableId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int Floor { get; set; }
    public int DisplayOrder { get; set; }
    public TableStatus Status { get; set; } = TableStatus.Available;
    public int? PositionX { get; set; }
    public int? PositionY { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<BookingTable> BookingTables { get; set; } = [];
}