using FujiReserve.Web.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FujiReserve.Web.Models.ViewModels.Manager;

public class TableManagementViewModel
{
    public List<TableRowDto> Tables     { get; set; } = [];
    public int TotalActive              { get; set; }
    public int TotalMaintenance         { get; set; }
    public int TotalInactive            { get; set; }
}

public class TableRowDto
{
    public int         TableId    { get; set; }
    public string      TableName  { get; set; } = string.Empty;
    public int         Capacity   { get; set; }
    public int         Floor      { get; set; }
    public TableStatus Status     { get; set; }
    public bool        IsActive   { get; set; }
    public bool        HasActiveBooking { get; set; }

    public string StatusLabel => Status switch
    {
        TableStatus.Available    => "Trống",
        TableStatus.Reserved     => "Đã đặt",
        TableStatus.Seated       => "Đang dùng",
        TableStatus.Maintenance  => "Bảo trì",
        _                        => Status.ToString()
    };

    public string StatusClass => Status switch
    {
        TableStatus.Available    => "badge-confirmed",
        TableStatus.Reserved     => "badge text-bg-primary",
        TableStatus.Seated       => "badge text-bg-warning",
        TableStatus.Maintenance  => "badge text-bg-secondary",
        _                        => ""
    };
}

public class TableEditViewModel
{
    public int    TableId   { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên bàn")]
    [MaxLength(20, ErrorMessage = "Tên bàn tối đa 20 ký tự")]
    [Display(Name = "Tên bàn")]
    public string TableName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập sức chứa")]
    [Range(1, 20, ErrorMessage = "Sức chứa từ 1 đến 20 người")]
    [Display(Name = "Sức chứa (người)")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn tầng")]
    [Display(Name = "Tầng")]
    public int Floor { get; set; }

    public bool IsNew => TableId == 0;
}