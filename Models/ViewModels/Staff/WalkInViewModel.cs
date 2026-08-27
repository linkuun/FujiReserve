namespace FujiReserve.Web.Models.ViewModels.Staff;

public class WalkInViewModel
{
    public int      TableId       { get; set; }
    public string   TableName     { get; set; } = string.Empty;
    public int      TableCapacity { get; set; }
    public int      Floor         { get; set; }
    public DateTime BookingTime   { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập số người")]
    [System.ComponentModel.DataAnnotations.Range(1, 100,
        ErrorMessage = "Số người phải từ 1 đến 100")]
    public int     PartySize  { get; set; } = 1;
    public string? GuestName  { get; set; }
    public string? GuestPhone { get; set; }
    
}