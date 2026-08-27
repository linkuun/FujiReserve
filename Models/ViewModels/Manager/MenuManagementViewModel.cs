using System.ComponentModel.DataAnnotations;

namespace FujiReserve.Web.Models.ViewModels.Manager;

public class MenuManagementViewModel
{
    public List<MenuCategoryMgmtDto> Categories        { get; set; } = [];
    public int?                      SelectedCategoryId { get; set; }
    public List<MenuItemMgmtDto>     Items             { get; set; } = [];
    public int                       TotalItems        { get; set; }
    public int                       TotalVisible      { get; set; }
    public int                       TotalCategories   { get; set; }
}

public class MenuCategoryMgmtDto
{
    public int    CategoryId   { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int    SortOrder    { get; set; }
    public bool   IsVisible    { get; set; }
    public int    ItemCount    { get; set; }
}

public class MenuItemMgmtDto
{
    public int     MenuItemId   { get; set; }
    public int     CategoryId   { get; set; }
    public string  CategoryName { get; set; } = string.Empty;
    public string  Name         { get; set; } = string.Empty;
    public string? Description  { get; set; }
    public decimal Price        { get; set; }
    public string? ImageUrl     { get; set; }
    public bool    IsVisible    { get; set; }
    public int     SortOrder    { get; set; }

    public string PriceDisplay => Price.ToString("N0") + " ₫";
}

// ── Category forms ──────────────────────────────────────

public class CategoryEditViewModel
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
    [MaxLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
    [Display(Name = "Tên danh mục")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Thứ tự hiển thị")]
    public int SortOrder { get; set; } = 0;

    [Display(Name = "Hiển thị")]
    public bool IsVisible { get; set; } = true;

    public bool IsNew => CategoryId == 0;
}

// ── MenuItem forms ──────────────────────────────────────

public class MenuItemEditViewModel
{
    public int MenuItemId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên món")]
    [MaxLength(100, ErrorMessage = "Tên món tối đa 100 ký tự")]
    [Display(Name = "Tên món ăn")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá")]
    [Range(0, 10000000, ErrorMessage = "Giá không hợp lệ")]
    [Display(Name = "Giá (VNĐ)")]
    public decimal Price { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int SortOrder { get; set; } = 0;

    [Display(Name = "Hiển thị trên menu")]
    public bool IsVisible { get; set; } = true;

    // Upload
    public IFormFile?  ImageFile     { get; set; }
    public string?     ExistingImage { get; set; }

    // Populate on GET
    public List<MenuCategoryMgmtDto> Categories { get; set; } = [];

    public bool IsNew => MenuItemId == 0;
}