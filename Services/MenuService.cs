using FujiReserve.Web.Data;
using FujiReserve.Web.Models.DTOs;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class MenuService : IMenuService
{
    private readonly FujiReserveDbContext _db;

    public MenuService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<List<MenuCategoryDto>> GetPublicMenuAsync()
    {
        return await _db.MenuCategories
            .Where(c => c.IsVisible)
            .OrderBy(c => c.SortOrder)
            .Select(c => new MenuCategoryDto
            {
                CategoryId   = c.CategoryId,
                CategoryName = c.CategoryName,
                SortOrder    = c.SortOrder,
                Items = c.MenuItems
                    .Where(m => m.IsVisible)
                    .OrderBy(m => m.SortOrder)
                    .Select(m => new MenuItemDto
                    {
                        MenuItemId  = m.MenuItemId,
                        Name        = m.Name,
                        Description = m.Description,
                        Price       = m.Price,
                        ImageUrl    = m.ImageUrl,
                        SortOrder   = m.SortOrder
                    })
                    .ToList()
            })
            .ToListAsync();
    }
}