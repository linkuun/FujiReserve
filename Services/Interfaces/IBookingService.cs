using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Models.ViewModels.Staff;

namespace FujiReserve.Web.Services.Interfaces;

public interface IBookingService
{
    // ── Public (guest) ─────────────────────────────────────
    Task<List<Table>> GetAvailableTablesAsync(DateTime bookingTime, int partySize);
    Task<int> CreateOnlineBookingAsync(BookingFormViewModel vm);
    Task<BookingConfirmationViewModel?> GetConfirmationAsync(int bookingId);

    // ── Staff: list & detail ───────────────────────────────
    Task<BookingListViewModel> GetBookingListAsync(
        DateOnly date, string? status, string? search);

    Task<BookingDetailViewModel?> GetBookingDetailAsync(int bookingId);

    // ── Staff: actions ─────────────────────────────────────

    /// UC-11: Seat – Confirmed → Seated, bàn → Seated
    Task SeatAsync(int bookingId);

    /// UC-12: Checkout – Seated → (complete), bàn → Available  BR-15
    Task CheckoutAsync(int bookingId);

    /// UC-13: Cancel – Confirmed → Cancelled, bàn → Available
    Task CancelAsync(int bookingId, string reason);

    /// UC-10: Edit booking (chỉ khi Confirmed)
    Task<BookingEditViewModel?> GetEditViewModelAsync(int bookingId);
    Task UpdateBookingAsync(BookingEditViewModel vm);

    /// UC-15/UC-16: Assign walk-in customer trực tiếp từ Timeline.
    /// BR-11, BR-16: tạo Booking Status=Seated ngay, mặc định 2 tiếng.
    Task<int> AssignWalkInAsync(
        FujiReserve.Web.Models.ViewModels.Staff.WalkInViewModel vm,
        int createdByUserId);

    /// Lấy ViewModel để Staff sửa giờ kết thúc booking (gia hạn/rút ngắn).
    /// Chỉ áp dụng khi Status = Confirmed hoặc Seated.
    Task<ExtendTimeViewModel?> GetExtendTimeViewModelAsync(int bookingId);
 
    /// Cập nhật EndTime. Validate chồng giờ với booking khác cùng bàn.
    Task ExtendTimeAsync(int bookingId, TimeOnly newEndTime);

    /// STF-03 (Kanban board): Lấy danh sách booking chia theo
    /// 4 cột: Sắp tới (trong 2h) / Đặt trước / Đang ngồi / No-show.
    Task<BookingBoardViewModel> GetBookingBoardAsync(
        DateOnly date, string? search);

    /// Tính lại Status của các bàn dựa trên booking thực tế đang giữ chỗ
    /// (Seated > Reserved nếu có Confirmed sắp tới trong 2h > Available).
    /// Dùng chung cho Cancel/Checkout/Edit và Background Job — thay cho
    /// việc set thẳng Status mà không kiểm tra booking khác trên bàn đó.
        Task RefreshTableStatusAsync(IEnumerable<int> tableIds);

    Task<BookingCreateViewModel> GetStaffCreateViewModelAsync(
        DateOnly? date, TimeOnly? slot, int partySize);

    Task<int> CreateStaffBookingAsync(BookingCreateViewModel vm, int createdByUserId);
}