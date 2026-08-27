namespace FujiReserve.Web.Models.Entities;

// Singleton – luôn có đúng 1 row (InfoId = 1)
public class RestaurantInfo
{
    public int InfoId { get; set; } = 1;
    public string RestaurantName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TimeOnly OpenTime { get; set; } = new TimeOnly(8, 0);
    public TimeOnly CloseTime { get; set; } = new TimeOnly(23, 0);
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}