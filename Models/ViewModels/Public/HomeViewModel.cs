namespace FujiReserve.Web.Models.ViewModels.Public;

public class HomeViewModel
{
    public string RestaurantName    { get; set; } = string.Empty;
    public string Address           { get; set; } = string.Empty;
    public string Phone             { get; set; } = string.Empty;
    public string? Description      { get; set; }
    public string OpenTime          { get; set; } = string.Empty;
    public string CloseTime         { get; set; } = string.Empty;
    public string? BannerUrl        { get; set; }
    public string? LogoUrl          { get; set; }
}