using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IUserManagementService
{
    Task<UserManagementViewModel> GetAllUsersAsync(int currentUserId);
    Task CreateUserAsync(CreateUserViewModel vm);
    Task<EditUserViewModel?> GetEditViewModelAsync(int userId);
    Task UpdateUserAsync(EditUserViewModel vm, int currentUserId);
    Task<ResetPasswordViewModel?> GetResetViewModelAsync(int userId);
    Task ResetPasswordAsync(int userId, string newPassword);
    Task ToggleActiveAsync(int userId, int currentUserId);
}