using FujiReserve.Web.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using FujiReserve.Web.Services;
using FujiReserve.Web.Services.Interfaces;
using FujiReserve.Web.Models;
using FujiReserve.Web.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

// ── MVC ─────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ── Database ─────────────────────────────────────────────────
builder.Services.AddDbContext<FujiReserveDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Authentication (Cookie-based) ────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath        = "/auth/login";
        options.AccessDeniedPath = "/auth/denied";
        options.ExpireTimeSpan   = TimeSpan.FromHours(8);   // 1 ca làm việc
        options.SlidingExpiration = true;
    });

// ── Authorization Policies ────────────────────────────────────
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("StaffOrManager", policy =>
        policy.RequireRole("Staff", "Manager"));

    options.AddPolicy("ManagerOnly", policy =>
        policy.RequireRole("Manager"));
});

// ── HttpContext (dùng trong Services nếu cần) ─────────────────
builder.Services.AddHttpContextAccessor();

// ── Services ──────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IStaffDashboardService, StaffDashboardService>();
builder.Services.AddScoped<ITimelineService, TimelineService>();
builder.Services.AddScoped<IManagerDashboardService, ManagerDashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ITableManagementService, TableManagementService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<IMenuManagementService, MenuManagementService>();

// ── Notification ──────────────────────────────────────────
builder.Services.Configure<NotificationOptions>(
    builder.Configuration.GetSection(NotificationOptions.Section));
builder.Services.AddScoped<INotificationService, NotificationService>();

// ── Background Job ────────────────────────────────────────
builder.Services.AddHostedService<BookingJobService>();

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// QUAN TRỌNG: Authentication trước Authorization
app.UseAuthentication();
app.UseAuthorization();

// ── Routes ───────────────────────────────────────────────────
// Staff area
app.MapControllerRoute(
    name: "staff",
    pattern: "staff/{action=Index}/{id?}",
    defaults: new { controller = "StaffDashboard" });

// Manager area
app.MapControllerRoute(
    name: "manager",
    pattern: "manager/{action=Index}/{id?}",
    defaults: new { controller = "ManagerDashboard" });

app.MapControllerRoute(
    name: "booking",
    pattern: "booking/{action=Create}/{id?}",
    defaults: new { controller = "Booking" });

app.MapControllerRoute(
    name: "bookingmanagement",
    pattern: "bookingmanagement/{action=Index}/{id?}",
    defaults: new { controller = "BookingManagement" });

app.MapControllerRoute(
    name: "timeline",
    pattern: "timeline/{action=Index}/{id?}",
    defaults: new { controller = "Timeline" });

app.MapControllerRoute(
    name: "walkin",
    pattern: "walkin/{action=Index}/{id?}",
    defaults: new { controller = "WalkIn" });

app.MapControllerRoute(
    name: "report",
    pattern: "report/{action=Index}/{id?}",
    defaults: new { controller = "Report" });

app.MapControllerRoute(
    name: "tablemanagement",
    pattern: "tablemanagement/{action=Index}/{id?}",
    defaults: new { controller = "TableManagement" });

app.MapControllerRoute(
    name: "usermanagement",
    pattern: "usermanagement/{action=Index}/{id?}",
    defaults: new { controller = "UserManagement" });

app.MapControllerRoute(
    name: "menumanagement",
    pattern: "menumanagement/{action=Index}/{id?}",
    defaults: new { controller = "MenuManagement" });

app.MapControllerRoute(
    name: "restaurantsettings",
    pattern: "restaurantsettings/{action=Index}/{id?}",
    defaults: new { controller = "RestaurantSettings" });

app.MapControllerRoute(
    name: "about",
    pattern: "about/{action=Index}/{id?}",
    defaults: new { controller = "About" });



// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ── Auto-migrate & seed on startup ───────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FujiReserveDbContext>();
    db.Database.Migrate();
}

app.Run();