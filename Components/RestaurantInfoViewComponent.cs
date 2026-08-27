using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Components;

/// <summary>
/// View Component hiển thị thông tin nhà hàng (dùng cho Footer).
/// Đọc trực tiếp từ RestaurantInfo, không phụ thuộc Controller nào –
/// dùng được ở mọi trang public (_Layout.cshtml).
/// </summary>
public class RestaurantInfoViewComponent : ViewComponent
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantInfoViewComponent(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var info = await _restaurantService.GetInfoAsync();
        return View(info);
    }
}