using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IManagerDashboardService
{
    Task<ManagerDashboardViewModel> GetDashboardAsync();
    Task<List<TrendPointDto>> GetTrendAsync(string period);
}