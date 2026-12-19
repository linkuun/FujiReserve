using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class MenuManagementService : IMenuManagementService
{
    private readonly FujiReserveDbContext _db;
    private readonly IWebHostEnvironment  _env;

    public MenuManagementService(
        FujiReserveDbContext db,
        IWebHostEnvironment  env)
    {
        _db  = db;
        _env = env;
    }

    // ════════════════════════════════════════════
    // OVERVIEW
    // ════════════════════════════════════════════

    public async Task<MenuManagementViewModel> GetOverviewAsync(int? categoryId)
    {
        var categories = await _db.MenuCategories
            .OrderBy(c => c.SortOrder)
            .Select(c => new MenuCategoryMgmtDto
            {
                CategoryId   = c.CategoryId,
                CategoryName = c.CategoryName,
                SortOrder    = c.SortOrder,
                IsVisible    = c.IsVisible,
                ItemCount    = c.MenuItems.Count
            })
            .ToListAsync();

        var selectedId = categoryId ?? categories.FirstOrDefault()?.CategoryId;

        var items = selectedId.HasValue
            ? await _db.MenuItems
                .Include(m => m.Category)
                .Where(m => m.CategoryId == selectedId)
                .OrderBy(m => m.SortOrder)
                .Select(m => new MenuItemMgmtDto
                {
                    MenuItemId   = m.MenuItemId,
                    CategoryId   = m.CategoryId,
                    CategoryName = m.Category.CategoryName,
                    Name         = m.Name,
                    Description  = m.Description,
                    Price        = m.Price,
                    ImageUrl     = m.ImageUrl,
                    IsVisible    = m.IsVisible,
                    SortOrder    = m.SortOrder
                })
                .ToListAsync()
            : [];

        var allItems = await _db.MenuItems.ToListAsync();

        return new MenuManagementViewModel
        {
            Categories         = categories,
            SelectedCategoryId = selectedId,
            Items              = items,
            TotalItems         = allItems.Count,
            TotalVisible       = allItems.Count(i => i.IsVisible),
            TotalCategories    = categories.Count
        };
    }

    // ════════════════════════════════════════════
    // CATEGORY
    // ════════════════════════════════════════════

    public async Task<List<MenuCategoryMgmtDto>> GetCategoriesAsync()
        => await _db.MenuCategories
            .OrderBy(c => c.SortOrder)
            .Select(c => new MenuCategoryMgmtDto
            {
                CategoryId   = c.CategoryId,
                CategoryName = c.CategoryName,
                SortOrder    = c.SortOrder,
                IsVisible    = c.IsVisible,
                ItemCount    = c.MenuItems.Count
            })
            .ToListAsync();

    public async Task<CategoryEditViewModel?> GetCategoryEditAsync(int categoryId)
    {
        var c = await _db.MenuCategories.FindAsync(categoryId);
        if (c is null) return null;
        return new CategoryEditViewModel
        {
            CategoryId   = c.CategoryId,
            CategoryName = c.CategoryName,
            SortOrder    = c.SortOrder,
            IsVisible    = c.IsVisible
        };
    }

    public async Task CreateCategoryAsync(CategoryEditViewModel vm)
    {
        var exists = await _db.MenuCategories
            .AnyAsync(c => c.CategoryName == vm.CategoryName.Trim());
        if (exists)
            throw new InvalidOperationException(
                $"Danh mục '{vm.CategoryName}' đã tồn tại.");

        var maxOrder = await _db.MenuCategories
            .Select(c => (int?)c.SortOrder)
            .MaxAsync() ?? 0;

        _db.MenuCategories.Add(new MenuCategory
        {
            CategoryName = vm.CategoryName.Trim(),
            SortOrder    = maxOrder + 1,
            IsVisible    = vm.IsVisible
        });
        await _db.SaveChangesAsync();
    }

    public async Task UpdateCategoryAsync(CategoryEditViewModel vm)
    {
        var cat = await _db.MenuCategories.FindAsync(vm.CategoryId)
            ?? throw new KeyNotFoundException("Không tìm thấy danh mục.");

        var dup = await _db.MenuCategories
            .AnyAsync(c => c.CategoryName == vm.CategoryName.Trim()
                        && c.CategoryId  != vm.CategoryId);
        if (dup)
            throw new InvalidOperationException(
                $"Tên danh mục '{vm.CategoryName}' đã được dùng.");

        cat.CategoryName = vm.CategoryName.Trim();
        cat.IsVisible    = vm.IsVisible;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        var hasItems = await _db.MenuItems
            .AnyAsync(m => m.CategoryId == categoryId);
        if (hasItems)
            throw new InvalidOperationException(
                "Không thể xoá danh mục đang có món ăn. Hãy chuyển hoặc xoá món trước.");

        var cat = await _db.MenuCategories.FindAsync(categoryId)
            ?? throw new KeyNotFoundException("Không tìm thấy danh mục.");

        _db.MenuCategories.Remove(cat);
        await _db.SaveChangesAsync();
    }

    // ════════════════════════════════════════════
    // MENU ITEM
    // ════════════════════════════════════════════

    public async Task<MenuItemEditViewModel> GetItemEditAsync(int? menuItemId)
    {
        var categories = await GetCategoriesAsync();

        if (menuItemId is null or 0)
            return new MenuItemEditViewModel { Categories = categories };

        var m = await _db.MenuItems.FindAsync(menuItemId);
        if (m is null)
            return new MenuItemEditViewModel { Categories = categories };

        return new MenuItemEditViewModel
        {
            MenuItemId    = m.MenuItemId,
            CategoryId    = m.CategoryId,
            Name          = m.Name,
            Description   = m.Description,
            Price         = m.Price,
            SortOrder     = m.SortOrder,
            IsVisible     = m.IsVisible,
            ExistingImage = m.ImageUrl,
            Categories    = categories
        };
    }

    public async Task CreateItemAsync(MenuItemEditViewModel vm)
    {
        var imageUrl = await SaveImageAsync(vm.ImageFile);

        var maxOrder = await _db.MenuItems
            .Where(m => m.CategoryId == vm.CategoryId)
            .Select(m => (int?)m.SortOrder)
            .MaxAsync() ?? 0;

        _db.MenuItems.Add(new MenuItem
        {
            CategoryId  = vm.CategoryId,
            Name        = vm.Name.Trim(),
            Description = vm.Description?.Trim(),
            Price       = vm.Price,
            ImageUrl    = imageUrl,
            IsVisible   = vm.IsVisible,
            SortOrder   = maxOrder + 1
        });
        await _db.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(MenuItemEditViewModel vm)
    {
        var item = await _db.MenuItems.FindAsync(vm.MenuItemId)
            ?? throw new KeyNotFoundException("Không tìm thấy món ăn.");

        // Upload ảnh mới nếu có
        if (vm.ImageFile is not null)
        {
            DeleteImage(item.ImageUrl);
            item.ImageUrl = await SaveImageAsync(vm.ImageFile);
        }

        // Đổi sang danh mục khác → xếp cuối danh mục mới (SortOrder cũ
        // không còn ý nghĩa ở danh mục khác). Giữ nguyên nếu không đổi danh mục.
        if (vm.CategoryId != item.CategoryId)
        {
            var maxOrder = await _db.MenuItems
                .Where(m => m.CategoryId == vm.CategoryId)
                .Select(m => (int?)m.SortOrder)
                .MaxAsync() ?? 0;
            item.SortOrder = maxOrder + 1;
        }

        item.CategoryId  = vm.CategoryId;
        item.Name        = vm.Name.Trim();
        item.Description = vm.Description?.Trim();
        item.Price       = vm.Price;
        item.IsVisible   = vm.IsVisible;
        await _db.SaveChangesAsync();
    }

    public async Task ToggleItemVisibilityAsync(int menuItemId)
    {
        var item = await _db.MenuItems.FindAsync(menuItemId)
            ?? throw new KeyNotFoundException("Không tìm thấy món ăn.");
        item.IsVisible = !item.IsVisible;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(int menuItemId)
    {
        var item = await _db.MenuItems.FindAsync(menuItemId)
            ?? throw new KeyNotFoundException("Không tìm thấy món ăn.");
        DeleteImage(item.ImageUrl);
        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync();
    }

    // ════════════════════════════════════════════
    // REORDER (kéo-thả)
    // ════════════════════════════════════════════

    public async Task ReorderCategoriesAsync(List<int> orderedCategoryIds)
    {
        var categories = await _db.MenuCategories
            .Where(c => orderedCategoryIds.Contains(c.CategoryId))
            .ToListAsync();

        for (int i = 0; i < orderedCategoryIds.Count; i++)
        {
            var cat = categories.FirstOrDefault(c => c.CategoryId == orderedCategoryIds[i]);
            if (cat is not null) cat.SortOrder = i;
        }
        await _db.SaveChangesAsync();
    }

    public async Task ReorderItemsAsync(int categoryId, List<int> orderedItemIds)
    {
        var items = await _db.MenuItems
            .Where(m => m.CategoryId == categoryId && orderedItemIds.Contains(m.MenuItemId))
            .ToListAsync();

        for (int i = 0; i < orderedItemIds.Count; i++)
        {
            var item = items.FirstOrDefault(m => m.MenuItemId == orderedItemIds[i]);
            if (item is not null) item.SortOrder = i;
        }
        await _db.SaveChangesAsync();
    }

    // ════════════════════════════════════════════
    // IMAGE HELPERS
    // ════════════════════════════════════════════

    private async Task<string?> SaveImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0) return null;

        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext     = Path.GetExtension(file.FileName).ToLower();
        if (!allowed.Contains(ext))
            throw new InvalidOperationException(
                "Chỉ chấp nhận ảnh JPG, PNG hoặc WebP.");

        if (file.Length > 5 * 1024 * 1024)
            throw new InvalidOperationException(
                "Kích thước ảnh tối đa 5MB.");

        var folder   = Path.Combine(_env.WebRootPath, "images", "uploads", "menu");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/uploads/menu/{fileName}";
    }

    private void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) return;
        var path = Path.Combine(_env.WebRootPath,
            imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(path)) File.Delete(path);
    }
}