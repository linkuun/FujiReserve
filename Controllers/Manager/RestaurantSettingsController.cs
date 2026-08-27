using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class RestaurantSettingsController : Controller
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantSettingsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    // GET /restaurantsettings
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Cài đặt nhà hàng";
        var vm = await _restaurantService.GetSettingsViewModelAsync();
        return View("~/Views/Manager/RestaurantSettings/Index.cshtml", vm);
    }

    // POST /restaurantsettings
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(RestaurantSettingsViewModel vm)
    {
        // Bỏ validate các file field – không bắt buộc upload
        ModelState.Remove(nameof(vm.LogoFile));
        ModelState.Remove(nameof(vm.BannerFile));

        if (!ModelState.IsValid)
        {
            // Re-populate existing images khi validation fail
            var current = await _restaurantService.GetSettingsViewModelAsync();
            vm.ExistingLogoUrl   = current.ExistingLogoUrl;
            vm.ExistingBannerUrl = current.ExistingBannerUrl;
            ViewData["Title"]    = "Cài đặt nhà hàng";
            return View("~/Views/Manager/RestaurantSettings/Index.cshtml", vm);
        }

        try
        {
            await _restaurantService.UpdateSettingsAsync(vm);
            TempData["Success"] = "Đã cập nhật thông tin nhà hàng thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var current = await _restaurantService.GetSettingsViewModelAsync();
            vm.ExistingLogoUrl   = current.ExistingLogoUrl;
            vm.ExistingBannerUrl = current.ExistingBannerUrl;
            ViewData["Title"]    = "Cài đặt nhà hàng";
            return View("~/Views/Manager/RestaurantSettings/Index.cshtml", vm);
        }
    }
}