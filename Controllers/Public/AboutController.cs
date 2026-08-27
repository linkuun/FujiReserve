using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Public;

public class AboutController : Controller
{
    private readonly IRestaurantService _restaurantService;

    public AboutController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    // GET /about
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Giới thiệu";
        var info = await _restaurantService.GetInfoAsync();

        var vm = new HomeViewModel
        {
            RestaurantName = info?.RestaurantName ?? "Fuji Restaurant",
            Address        = info?.Address        ?? string.Empty,
            Phone          = info?.Phone          ?? string.Empty,
            Description    = info?.Description,
            OpenTime       = info?.OpenTime.ToString("HH:mm")  ?? "08:00",
            CloseTime      = info?.CloseTime.ToString("HH:mm") ?? "23:00",
            LogoUrl        = info?.LogoUrl,
            BannerUrl      = info?.BannerUrl
        };

        return View(vm);
    }
}