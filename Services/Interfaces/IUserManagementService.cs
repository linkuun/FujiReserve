using FujiReserve.Web.Models.ViewModels.Manager;

namespace FujiReserve.Web.Services.Interfaces;

public interface IUserManagementService
{
    Task<UserManagementViewModel> GetAllUsersAsync(int currentUserId);
    Task CreateUserAsync(CreateUserViewModel vm);
    Task<ResetPasswordViewModel?> GetResetViewModelAsync(int userId);
    Task ResetPasswordAsync(int userId, string newPassword);
    Task ToggleActiveAsync(int userId, int currentUserId);
}