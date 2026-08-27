using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class TableManagementController : Controller
{
    private readonly ITableManagementService _tableService;

    public TableManagementController(ITableManagementService tableService)
    {
        _tableService = tableService;
    }

    // GET /tablemanagement
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Quản lý bàn";
        var vm = await _tableService.GetAllTablesAsync();
        return View("~/Views/Manager/TableManagement/Index.cshtml", vm);
    }

    // GET /tablemanagement/create
    public IActionResult Create()
    {
        ViewData["Title"] = "Thêm bàn mới";
        return View("~/Views/Manager/TableManagement/Edit.cshtml",
            new TableEditViewModel());
    }

    // POST /tablemanagement/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TableEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Thêm bàn mới";
            return View("~/Views/Manager/TableManagement/Edit.cshtml", vm);
        }
        try
        {
            await _tableService.CreateTableAsync(vm);
            TempData["Success"] = $"Đã thêm bàn {vm.TableName} thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Thêm bàn mới";
            return View("~/Views/Manager/TableManagement/Edit.cshtml", vm);
        }
    }

    // GET /tablemanagement/edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _tableService.GetEditViewModelAsync(id);
        if (vm is null) return NotFound();

        ViewData["Title"] = $"Sửa bàn {vm.TableName}";
        return View("~/Views/Manager/TableManagement/Edit.cshtml", vm);
    }

    // POST /tablemanagement/edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TableEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Sửa thông tin bàn";
            return View("~/Views/Manager/TableManagement/Edit.cshtml", vm);
        }
        try
        {
            await _tableService.UpdateTableAsync(vm);
            TempData["Success"] = "Đã cập nhật thông tin bàn.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Sửa thông tin bàn";
            return View("~/Views/Manager/TableManagement/Edit.cshtml", vm);
        }
    }

    // POST /tablemanagement/togglemaintenance/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMaintenance(int id)
    {
        try
        {
            await _tableService.ToggleMaintenanceAsync(id);
            TempData["Success"] = "Đã cập nhật trạng thái bảo trì.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST /tablemanagement/toggleactive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        try
        {
            await _tableService.ToggleActiveAsync(id);
            TempData["Success"] = "Đã cập nhật trạng thái hiển thị.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}