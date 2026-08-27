using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Auth;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FujiReserve.Web.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // GET /auth/login
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        // Nếu đã login rồi thì redirect luôn
        if (User.Identity?.IsAuthenticated == true)
            return RedirectByRole();

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST /auth/login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = await _authService.ValidateCredentialsAsync(vm.Username, vm.Password);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
            return View(vm);
        }

        // Tạo Claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name,           user.Username),
            new(ClaimTypes.GivenName,      user.FullName),
            new(ClaimTypes.Role,           user.Role.ToString())
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc   = DateTimeOffset.UtcNow.AddHours(8)
            });

        // Redirect an toàn theo role
        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return RedirectByRole();
    }

    // POST /auth/logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    // GET /auth/denied
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Denied()
    {
        return View();
    }

    // ── Private helpers ──────────────────────────────────────

    private IActionResult RedirectByRole()
    {
        if (User.IsInRole(UserRole.Manager.ToString()))
            return RedirectToAction("Index", "ManagerDashboard");

        return RedirectToAction("Index", "StaffDashboard");
    }
}