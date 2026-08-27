namespace FujiReserve.Web.Models.DTOs;

public class MenuItemDto
{
    public int     MenuItemId  { get; set; }
    public string  Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price       { get; set; }
    public string? ImageUrl    { get; set; }
    public int     SortOrder   { get; set; }
}