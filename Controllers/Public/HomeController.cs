using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Public;

public class HomeController : Controller
{
    private readonly IRestaurantService _restaurantService;

    public HomeController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    // GET /
    public async Task<IActionResult> Index()
    {
        var info = await _restaurantService.GetInfoAsync();

        var vm = new HomeViewModel
        {
            RestaurantName = info?.RestaurantName ?? "Fuji Restaurant",
            Address        = info?.Address        ?? string.Empty,
            Phone          = info?.Phone          ?? string.Empty,
            Description    = info?.Description,
            OpenTime       = info?.OpenTime.ToString("HH:mm")  ?? "08:00",
            CloseTime      = info?.CloseTime.ToString("HH:mm") ?? "23:00",
            BannerUrl      = info?.BannerUrl,
            LogoUrl        = info?.LogoUrl
        };

        return View(vm);
    }

    // GET /Home/Error
    // Không gọi service nào ở đây — nếu lỗi xảy ra do DB/service down,
    // trang Error vẫn phải hiển thị được, không được phụ thuộc dữ liệu.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}