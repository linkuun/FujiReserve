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
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/MenuManagement/_CategoryFormPartial.cshtml",
                new CategoryEditViewModel());

        return RedirectToAction(nameof(Index));
    }

    // POST /menumanagement/createcategory
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Manager/MenuManagement/_CategoryFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _menuService.CreateCategoryAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Đã thêm danh mục '{vm.CategoryName}'.";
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

    // GET /menumanagement/editcategory/5
    public async Task<IActionResult> EditCategory(int id)
    {
        var vm = await _menuService.GetCategoryEditAsync(id);
        if (vm is null) return NotFound();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/MenuManagement/_CategoryFormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }

    // POST /menumanagement/editcategory/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            if (isAjax) return PartialView("~/Views/Manager/MenuManagement/_CategoryFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _menuService.UpdateCategoryAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = "Đã cập nhật danh mục.";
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
        var vm = await _menuService.GetItemEditAsync(null);
        if (categoryId.HasValue) vm.CategoryId = categoryId.Value;

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/MenuManagement/_ItemFormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }

    // POST /menumanagement/createitem
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateItem(MenuItemEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            vm.Categories = await _menuService.GetCategoriesAsync();
            if (isAjax) return PartialView("~/Views/Manager/MenuManagement/_ItemFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _menuService.CreateItemAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = $"Đã thêm món '{vm.Name}'.";
            return RedirectToAction(nameof(Index), new { categoryId = vm.CategoryId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Categories = await _menuService.GetCategoriesAsync();
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // GET /menumanagement/edititem/5
    public async Task<IActionResult> EditItem(int id)
    {
        var vm = await _menuService.GetItemEditAsync(id);
        if (vm.MenuItemId == 0) return NotFound();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Manager/MenuManagement/_ItemFormPartial.cshtml", vm);

        return RedirectToAction(nameof(Index));
    }

    // POST /menumanagement/edititem/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditItem(MenuItemEditViewModel vm)
    {
        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (!ModelState.IsValid)
        {
            vm.Categories = await _menuService.GetCategoriesAsync();
            if (isAjax) return PartialView("~/Views/Manager/MenuManagement/_ItemFormPartial.cshtml", vm);
            return RedirectToAction(nameof(Index));
        }
        try
        {
            await _menuService.UpdateItemAsync(vm);
            if (isAjax) return Json(new { success = true });
            TempData["Success"] = "Đã cập nhật món ăn.";
            return RedirectToAction(nameof(Index), new { categoryId = vm.CategoryId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Categories = await _menuService.GetCategoriesAsync();
            if (isAjax) return Json(new { success = false, error = ex.Message });
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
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

    // POST /menumanagement/reordercategories
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReorderCategories(List<int> categoryIds)
    {
        try
        {
            await _menuService.ReorderCategoriesAsync(categoryIds);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    // POST /menumanagement/reorderitems
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReorderItems(int categoryId, List<int> itemIds)
    {
        try
        {
            await _menuService.ReorderItemsAsync(categoryId, itemIds);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }
}