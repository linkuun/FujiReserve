using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IRestaurantService
{
    // Dùng cho public pages (Home, About)
    Task<RestaurantInfo?> GetInfoAsync();

    // Dùng cho Manager Settings
    Task<RestaurantSettingsViewModel> GetSettingsViewModelAsync();
    Task UpdateSettingsAsync(RestaurantSettingsViewModel vm);
}