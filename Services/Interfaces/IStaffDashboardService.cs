using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IStaffDashboardService
{
    Task<StaffDashboardViewModel> GetDashboardAsync();
    Task<List<TrendPointDto>> GetTrendAsync(string period);
}