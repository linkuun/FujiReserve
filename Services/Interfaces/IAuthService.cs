using FujiReserve.Web.Models.Entities;

namespace FujiReserve.Web.Services.Interfaces;

public interface IAuthService
{
    /// <summary>
    /// Xác thực username + password.
    /// Trả về AppUser nếu hợp lệ, null nếu sai.
    /// </summary>
    Task<AppUser?> ValidateCredentialsAsync(string username, string password);
}