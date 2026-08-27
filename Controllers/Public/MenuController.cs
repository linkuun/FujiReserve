using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Public;

public class MenuController : Controller
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    // GET /menu
    public async Task<IActionResult> Index(int? categoryId = null)
    {
        var categories = await _menuService.GetPublicMenuAsync();

        var vm = new MenuViewModel
        {
            Categories         = categories,
            SelectedCategoryId = categoryId ?? categories.FirstOrDefault()?.CategoryId
        };

        return View(vm);
    }
}