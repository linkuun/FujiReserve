using FujiReserve.Web.Models.ViewModels.Staff;

namespace FujiReserve.Web.Services.Interfaces;

public interface IStaffDashboardService
{
    Task<StaffDashboardViewModel> GetDashboardAsync();
}