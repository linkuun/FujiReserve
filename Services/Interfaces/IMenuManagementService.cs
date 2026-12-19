using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IMenuManagementService
{
    // ── Overview ───────────────────────────────────────────
    Task<MenuManagementViewModel> GetOverviewAsync(int? categoryId);

    // ── Category CRUD ──────────────────────────────────────
    Task<List<MenuCategoryMgmtDto>> GetCategoriesAsync();
    Task<CategoryEditViewModel?> GetCategoryEditAsync(int categoryId);
    Task CreateCategoryAsync(CategoryEditViewModel vm);
    Task UpdateCategoryAsync(CategoryEditViewModel vm);
    Task DeleteCategoryAsync(int categoryId);

    // ── MenuItem CRUD ──────────────────────────────────────
    Task<MenuItemEditViewModel> GetItemEditAsync(int? menuItemId);
    Task CreateItemAsync(MenuItemEditViewModel vm);
    Task UpdateItemAsync(MenuItemEditViewModel vm);
    Task ToggleItemVisibilityAsync(int menuItemId);
    Task DeleteItemAsync(int menuItemId);

    // ── Reorder (kéo-thả) ───────────────────────────────────
    Task ReorderCategoriesAsync(List<int> orderedCategoryIds);
    Task ReorderItemsAsync(int categoryId, List<int> orderedItemIds);
}