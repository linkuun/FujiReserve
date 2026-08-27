using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class AuthService : IAuthService
{
    private readonly FujiReserveDbContext _db;

    public AuthService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<AppUser?> ValidateCredentialsAsync(string username, string password)
    {
        // Tìm user theo username, chỉ lấy account đang active
        var normalizedUsername = username.Trim().ToLower();
        var user = await _db.AppUsers
            .FirstOrDefaultAsync(u =>
                u.Username == normalizedUsername &&
                u.IsActive == true);

        if (user is null) return null;

        // Verify password với BCrypt hash
        bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

        return isValid ? user : null;
    }
}