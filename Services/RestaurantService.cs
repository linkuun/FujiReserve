using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class RestaurantService : IRestaurantService
{
    private readonly FujiReserveDbContext _db;
    private readonly IWebHostEnvironment  _env;

    public RestaurantService(
        FujiReserveDbContext db,
        IWebHostEnvironment  env)
    {
        _db  = db;
        _env = env;
    }

    public async Task<RestaurantInfo?> GetInfoAsync()
        => await _db.RestaurantInfos.FirstOrDefaultAsync(r => r.InfoId == 1);

    public async Task<RestaurantSettingsViewModel> GetSettingsViewModelAsync()
    {
        var info = await GetInfoAsync();
        if (info is null)
            return new RestaurantSettingsViewModel();

        return new RestaurantSettingsViewModel
        {
            RestaurantName   = info.RestaurantName,
            Address          = info.Address,
            Phone            = info.Phone,
            Description      = info.Description,
            OpenTime         = info.OpenTime,
            CloseTime        = info.CloseTime,
            ExistingLogoUrl  = info.LogoUrl,
            ExistingBannerUrl = info.BannerUrl
        };
    }

    public async Task UpdateSettingsAsync(RestaurantSettingsViewModel vm)
    {
        var info = await _db.RestaurantInfos.FindAsync(1)
            ?? throw new InvalidOperationException(
                "Không tìm thấy thông tin nhà hàng.");

        // Validate giờ đóng cửa phải sau giờ mở cửa
        if (vm.CloseTime <= vm.OpenTime)
            throw new InvalidOperationException(
                "Giờ đóng cửa phải sau giờ mở cửa.");

        // Upload logo
        if (vm.LogoFile is not null)
        {
            DeleteImage(info.LogoUrl);
            info.LogoUrl = await SaveImageAsync(vm.LogoFile, "settings");
        }

        // Upload banner
        if (vm.BannerFile is not null)
        {
            DeleteImage(info.BannerUrl);
            info.BannerUrl = await SaveImageAsync(vm.BannerFile, "settings");
        }

        info.RestaurantName = vm.RestaurantName.Trim();
        info.Address        = vm.Address.Trim();
        info.Phone          = vm.Phone.Trim();
        info.Description    = vm.Description?.Trim();
        info.OpenTime       = vm.OpenTime;
        info.CloseTime      = vm.CloseTime;
        info.UpdatedAt      = DateTime.Now;

        await _db.SaveChangesAsync();
    }

    // ── Image helpers ──────────────────────────────────────

    private async Task<string?> SaveImageAsync(IFormFile file, string subfolder)
    {
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext     = Path.GetExtension(file.FileName).ToLower();
        if (!allowed.Contains(ext))
            throw new InvalidOperationException(
                "Chỉ chấp nhận ảnh JPG, PNG hoặc WebP.");

        if (file.Length > 5 * 1024 * 1024)
            throw new InvalidOperationException("Kích thước ảnh tối đa 5MB.");

        var folder = Path.Combine(
            _env.WebRootPath, "images", "uploads", subfolder);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/uploads/{subfolder}/{fileName}";
    }

    private void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) return;
        var path = Path.Combine(
            _env.WebRootPath,
            imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(path)) File.Delete(path);
    }
}