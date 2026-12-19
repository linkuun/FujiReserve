using System.ComponentModel.DataAnnotations;
using FujiReserve.Web.Models.Enums;

namespace FujiReserve.Web.Models.ViewModels.Manager;

public class UserManagementViewModel
{
    public List<AppUserDto> Users         { get; set; } = [];
    public int              CurrentUserId { get; set; }
    public int              TotalStaff    { get; set; }
    public int              TotalManager  { get; set; }
    public int              TotalInactive { get; set; }
}

public class AppUserDto
{
    public int      UserId      { get; set; }
    public string   FullName    { get; set; } = string.Empty;
    public string   Username    { get; set; } = string.Empty;
    public string?  PhoneNumber { get; set; }
    public UserRole Role        { get; set; }
    public bool     IsActive    { get; set; }
    public DateTime CreatedAt   { get; set; }

    public string RoleDisplay => Role == UserRole.Manager ? "Manager" : "Staff";
    public string RoleBadgeClass => Role == UserRole.Manager
        ? "badge text-bg-warning"
        : "badge text-bg-secondary";
    public string CreatedAtDisplay => CreatedAt.ToString("dd/MM/yyyy");
}

public class CreateUserViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    [MaxLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự")]
    [RegularExpression(@"^[a-zA-Z0-9_\.]+$",
        ErrorMessage = "Chỉ cho phép chữ cái, số, dấu _ và dấu .")]
    [Display(Name = "Tên đăng nhập")]
    public string Username { get; set; } = string.Empty;

    [RegularExpression(@"^0\d{9}$", ErrorMessage = "SĐT không hợp lệ (10 số, bắt đầu bằng 0)")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò")]
    [Display(Name = "Vai trò")]
    public UserRole Role { get; set; } = UserRole.Staff;
}

public class EditUserViewModel
{
    public int    UserId   { get; set; }
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^0\d{9}$", ErrorMessage = "SĐT không hợp lệ (10 số, bắt đầu bằng 0)")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn vai trò")]
    [Display(Name = "Vai trò")]
    public UserRole Role { get; set; }
}

public class ResetPasswordViewModel
{
    public int    UserId   { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
    [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu mới")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu mới")]
    public string ConfirmPassword { get; set; } = string.Empty;
}