namespace FujiReserve.Web.Models.DTOs;

public class MenuCategoryDto
{
    public int               CategoryId   { get; set; }
    public string            CategoryName { get; set; } = string.Empty;
    public int               SortOrder    { get; set; }
    public List<MenuItemDto> Items        { get; set; } = [];
}