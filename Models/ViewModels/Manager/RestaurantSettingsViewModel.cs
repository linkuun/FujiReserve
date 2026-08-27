using System.ComponentModel.DataAnnotations;

namespace FujiReserve.Web.Models.ViewModels.Manager;

public class RestaurantSettingsViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên nhà hàng")]
    [MaxLength(100, ErrorMessage = "Tên tối đa 100 ký tự")]
    [Display(Name = "Tên nhà hàng")]
    public string RestaurantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    [MaxLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự")]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^(0|\+84)[3-9][0-9]{8}$|^\d{10,11}$",
        ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Mô tả tối đa 1000 ký tự")]
    [Display(Name = "Mô tả ngắn")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ mở cửa")]
    [Display(Name = "Giờ mở cửa")]
    public TimeOnly OpenTime { get; set; } = new TimeOnly(8, 0);

    [Required(ErrorMessage = "Vui lòng chọn giờ đóng cửa")]
    [Display(Name = "Giờ đóng cửa")]
    public TimeOnly CloseTime { get; set; } = new TimeOnly(23, 0);

    // Upload fields
    [Display(Name = "Logo nhà hàng")]
    public IFormFile? LogoFile   { get; set; }

    [Display(Name = "Ảnh banner")]
    public IFormFile? BannerFile { get; set; }

    // Existing URLs – hiển thị preview
    public string? ExistingLogoUrl   { get; set; }
    public string? ExistingBannerUrl { get; set; }

    // Helpers
    public string OpenTimeStr  => OpenTime.ToString("HH:mm");
    public string CloseTimeStr => CloseTime.ToString("HH:mm");
}