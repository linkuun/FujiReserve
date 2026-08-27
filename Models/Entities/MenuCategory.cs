namespace FujiReserve.Web.Models.Entities;

public class MenuCategory
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 0;
    public bool IsVisible { get; set; } = true;

    // Navigation
    public ICollection<MenuItem> MenuItems { get; set; } = [];
}