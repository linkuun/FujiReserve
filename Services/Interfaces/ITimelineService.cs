using FujiReserve.Web.Models.ViewModels.Staff;

namespace FujiReserve.Web.Services.Interfaces;

public interface ITimelineService
{
    /// <summary>
    /// Lấy dữ liệu timeline cho 1 ngày cụ thể.
    /// BR-17: chỉ vẽ trong khung giờ mở cửa.
    /// BR-18: chỉ Confirmed/Seated được vẽ block.
    /// </summary>
    Task<TimelineViewModel> GetTimelineAsync(DateOnly date);

    /// <summary>
    /// Kiểm tra 1 bàn có đang bận tại thời điểm cụ thể không.
    /// Dùng để quyết định walk-in tại đúng giờ user click (BR-19).
    /// </summary>
    Task<bool> IsTableOccupiedAtAsync(int tableId, DateTime checkTime);
}