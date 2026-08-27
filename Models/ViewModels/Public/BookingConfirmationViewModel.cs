namespace FujiReserve.Web.Models.ViewModels.Public;

public class BookingConfirmationViewModel
{
    public int          BookingId    { get; set; }
    public string       GuestName    { get; set; } = string.Empty;
    public string       GuestPhone   { get; set; } = string.Empty; // Masked
    public DateTime     BookingTime  { get; set; }
    public int          PartySize    { get; set; }
    public List<string> TableNames   { get; set; } = [];
    public bool         SmsSent      { get; set; }
    public bool         IsMerged     { get; set; }
}