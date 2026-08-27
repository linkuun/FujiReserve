namespace FujiReserve.Web.Models.Entities;

public class MenuItem
{
    public int MenuItemId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsVisible { get; set; } = true;
    public int SortOrder { get; set; } = 0;

    // Navigation
    public MenuCategory Category { get; set; } = null!;
}