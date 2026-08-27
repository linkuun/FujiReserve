using System.ComponentModel.DataAnnotations;

namespace FujiReserve.Web.Models.ViewModels.Public;

public class BookingFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string GuestName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^(0|\+84)[3-9][0-9]{8}$",
        ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string GuestPhone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email (tuỳ chọn)")]
    public string? GuestEmail { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày")]
    [Display(Name = "Ngày đặt bàn")]
    public DateOnly BookingDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Vui lòng chọn giờ")]
    [Display(Name = "Giờ đến")]
    public TimeOnly BookingSlot { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số người")]
    [Range(1, 100, ErrorMessage = "Số người phải từ 1 đến 100")]
    [Display(Name = "Số người")]
    public int PartySize { get; set; } = 2;

    [MaxLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự")]
    [Display(Name = "Ghi chú đặc biệt")]
    public string? Notes { get; set; }

    // Populate by Controller on GET – không bind từ form
    public List<TimeOnly> AvailableSlots { get; set; } = [];
}