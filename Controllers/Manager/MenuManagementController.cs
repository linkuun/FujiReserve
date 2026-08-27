using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class MenuManagementController : Controller
{
    private readonly IMenuManagementService _menuService;

    public MenuManagementController(IMenuManagementService menuService)
    {
        _menuService = menuService;
    }

    // ── Overview ───────────────────────────────────────────

    // GET /menumanagement
    public async Task<IActionResult> Index(int? categoryId = null)
    {
        ViewData["Title"] = "Quản lý thực đơn";
        var vm = await _menuService.GetOverviewAsync(categoryId);
        return View("~/Views/Manager/MenuManagement/Index.cshtml", vm);
    }

    // ── Categories ─────────────────────────────────────────

    // GET /menumanagement/createcategory
    public IActionResult CreateCategory()
    {
        ViewData["Title"] = "Thêm danh mục";
        return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml",
            new CategoryEditViewModel());
    }

    // POST /menumanagement/createcategory
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Thêm danh mục";
            return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml", vm);
        }
        try
        {
            await _menuService.CreateCategoryAsync(vm);
            TempData["Success"] = $"Đã thêm danh mục '{vm.CategoryName}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Thêm danh mục";
            return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml", vm);
        }
    }

    // GET /menumanagement/editcategory/5
    public async Task<IActionResult> EditCategory(int id)
    {
        var vm = await _menuService.GetCategoryEditAsync(id);
        if (vm is null) return NotFound();
        ViewData["Title"] = $"Sửa danh mục – {vm.CategoryName}";
        return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml", vm);
    }

    // POST /menumanagement/editcategory/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Sửa danh mục";
            return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml", vm);
        }
        try
        {
            await _menuService.UpdateCategoryAsync(vm);
            TempData["Success"] = "Đã cập nhật danh mục.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Sửa danh mục";
            return View("~/Views/Manager/MenuManagement/CategoryEdit.cshtml", vm);
        }
    }

    // POST /menumanagement/deletecategory/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            await _menuService.DeleteCategoryAsync(id);
            TempData["Success"] = "Đã xoá danh mục.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // ── Menu Items ─────────────────────────────────────────

    // GET /menumanagement/createitem?categoryId=2
    public async Task<IActionResult> CreateItem(int? categoryId = null)
    {
        ViewData["Title"] = "Thêm món ăn";
        var vm = await _menuService.GetItemEditAsync(null);
        if (categoryId.HasValue) vm.CategoryId = categoryId.Value;
        return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
    }

    // POST /menumanagement/createitem
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateItem(MenuItemEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = (await _menuService.GetCategoriesAsync());
            ViewData["Title"] = "Thêm món ăn";
            return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
        }
        try
        {
            await _menuService.CreateItemAsync(vm);
            TempData["Success"] = $"Đã thêm món '{vm.Name}'.";
            return RedirectToAction(nameof(Index),
                new { categoryId = vm.CategoryId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Categories = await _menuService.GetCategoriesAsync();
            ViewData["Title"] = "Thêm món ăn";
            return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
        }
    }

    // GET /menumanagement/edititem/5
    public async Task<IActionResult> EditItem(int id)
    {
        var vm = await _menuService.GetItemEditAsync(id);
        if (vm.MenuItemId == 0) return NotFound();
        ViewData["Title"] = $"Sửa món – {vm.Name}";
        return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
    }

    // POST /menumanagement/edititem/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditItem(MenuItemEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await _menuService.GetCategoriesAsync();
            ViewData["Title"] = "Sửa món ăn";
            return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
        }
        try
        {
            await _menuService.UpdateItemAsync(vm);
            TempData["Success"] = "Đã cập nhật món ăn.";
            return RedirectToAction(nameof(Index),
                new { categoryId = vm.CategoryId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Categories = await _menuService.GetCategoriesAsync();
            ViewData["Title"] = "Sửa món ăn";
            return View("~/Views/Manager/MenuManagement/ItemEdit.cshtml", vm);
        }
    }

    // POST /menumanagement/toggleitem/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleItem(int id, int categoryId)
    {
        try
        {
            await _menuService.ToggleItemVisibilityAsync(id);
            TempData["Success"] = "Đã cập nhật trạng thái hiển thị.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { categoryId });
    }

    // POST /menumanagement/deleteitem/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id, int categoryId)
    {
        try
        {
            await _menuService.DeleteItemAsync(id);
            TempData["Success"] = "Đã xoá món ăn.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { categoryId });
    }
}