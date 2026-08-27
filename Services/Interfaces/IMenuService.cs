using FujiReserve.Web.Models.DTOs;

namespace FujiReserve.Web.Services.Interfaces;

public interface IMenuService
{
    /// <summary>
    /// Lấy toàn bộ danh mục và món ăn đang visible.
    /// Dùng cho trang public Menu (UC-01).
    /// </summary>
    Task<List<MenuCategoryDto>> GetPublicMenuAsync();
}