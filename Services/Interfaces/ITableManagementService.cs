using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface ITableManagementService
{
    Task<TableManagementViewModel> GetAllTablesAsync();
    Task<TableEditViewModel?> GetEditViewModelAsync(int tableId);
    Task CreateTableAsync(TableEditViewModel vm);
    Task UpdateTableAsync(TableEditViewModel vm);
    Task ToggleMaintenanceAsync(int tableId);
    Task ToggleActiveAsync(int tableId);
    Task DeleteTableAsync(int tableId);
    Task ReorderTablesAsync(int floor, List<int> orderedTableIds);
}