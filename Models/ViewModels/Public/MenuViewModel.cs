using FujiReserve.Web.Models.DTOs;

namespace FujiReserve.Web.Models.ViewModels.Public;

public class MenuViewModel
{
    public List<MenuCategoryDto> Categories        { get; set; } = [];
    public int?                  SelectedCategoryId { get; set; }
}