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
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/TableManagement/_FormPartial.cshtml",
                new TableEditViewModel());

        return RedirectToAction(nameof(Index));
    }

    // POST /tablemanagement/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TableEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Manager/TableManagement/_FormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _tableService.CreateTableAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Đã thêm bàn {vm.TableName} thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // GET /tablemanagement/edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _tableService.GetEditViewModelAsync(id);
        if (vm is null) return NotFound();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/TableManagement/_FormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }

    // POST /tablemanagement/edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TableEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Manager/TableManagement/_FormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _tableService.UpdateTableAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = "Đã cập nhật thông tin bàn.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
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

    // POST /tablemanagement/delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _tableService.DeleteTableAsync(id);
            TempData["Success"] = "Đã xoá bàn.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST /tablemanagement/reorder
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder(int floor, List<int> tableIds)
    {
        try
        {
            await _tableService.ReorderTablesAsync(floor, tableIds);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }
}