using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IReportService
{
    /// <summary>
    /// Tổng hợp báo cáo theo khoảng ngày.
    /// Bao gồm KPI summary và daily breakdown table.
    /// </summary>
    Task<ReportViewModel> GetReportAsync(DateOnly from, DateOnly to);
}