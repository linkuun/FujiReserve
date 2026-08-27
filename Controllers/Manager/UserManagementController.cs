using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FujiReserve.Web.Controllers.Manager;

[Authorize(Policy = "ManagerOnly")]
public class UserManagementController : Controller
{
    private readonly IUserManagementService _userService;

    public UserManagementController(IUserManagementService userService)
    {
        _userService = userService;
    }

    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id : 0;

    // GET /usermanagement
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Quản lý tài khoản";
        var vm = await _userService.GetAllUsersAsync(CurrentUserId);
        return View("~/Views/Manager/UserManagement/Index.cshtml", vm);
    }

    // GET /usermanagement/create
    public IActionResult Create()
    {
        ViewData["Title"] = "Tạo tài khoản mới";
        return View("~/Views/Manager/UserManagement/Create.cshtml",
            new CreateUserViewModel());
    }

    // POST /usermanagement/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Tạo tài khoản mới";
            return View("~/Views/Manager/UserManagement/Create.cshtml", vm);
        }
        try
        {
            await _userService.CreateUserAsync(vm);
            TempData["Success"] =
                $"Đã tạo tài khoản '{vm.Username}' thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Tạo tài khoản mới";
            return View("~/Views/Manager/UserManagement/Create.cshtml", vm);
        }
    }

    // GET /usermanagement/resetpassword/5
    public async Task<IActionResult> ResetPassword(int id)
    {
        var vm = await _userService.GetResetViewModelAsync(id);
        if (vm is null) return NotFound();

        ViewData["Title"] = $"Reset mật khẩu – {vm.FullName}";
        return View("~/Views/Manager/UserManagement/ResetPassword.cshtml", vm);
    }

    // POST /usermanagement/resetpassword/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Reset mật khẩu";
            return View("~/Views/Manager/UserManagement/ResetPassword.cshtml", vm);
        }
        try
        {
            await _userService.ResetPasswordAsync(vm.UserId, vm.NewPassword);
            TempData["Success"] =
                $"Đã reset mật khẩu cho '{vm.Username}' thành công.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["Title"] = "Reset mật khẩu";
            return View("~/Views/Manager/UserManagement/ResetPassword.cshtml", vm);
        }
    }

    // POST /usermanagement/toggleactive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        try
        {
            await _userService.ToggleActiveAsync(id, CurrentUserId);
            TempData["Success"] = "Đã cập nhật trạng thái tài khoản.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}