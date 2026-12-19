using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class UserManagementService : IUserManagementService
{
    private readonly FujiReserveDbContext _db;

    public UserManagementService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<UserManagementViewModel> GetAllUsersAsync(int currentUserId)
    {
        var users = await _db.AppUsers
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .Select(u => new AppUserDto
            {
                UserId      = u.UserId,
                FullName    = u.FullName,
                Username    = u.Username,
                PhoneNumber = u.PhoneNumber,
                Role        = u.Role,
                IsActive    = u.IsActive,
                CreatedAt   = u.CreatedAt
            })
            .ToListAsync();

        return new UserManagementViewModel
        {
            Users         = users,
            CurrentUserId = currentUserId,
            TotalStaff    = users.Count(u => u.Role == UserRole.Staff),
            TotalManager  = users.Count(u => u.Role == UserRole.Manager),
            TotalInactive = users.Count(u => !u.IsActive)
        };
    }

    public async Task CreateUserAsync(CreateUserViewModel vm)
    {
        // Guard: username không được trùng
        var exists = await _db.AppUsers
            .AnyAsync(u => u.Username == vm.Username.Trim().ToLower());
        if (exists)
            throw new InvalidOperationException(
                $"Tên đăng nhập '{vm.Username}' đã tồn tại.");

        _db.AppUsers.Add(new AppUser
        {
            FullName     = vm.FullName.Trim(),
            Username     = vm.Username.Trim().ToLower(),
            PhoneNumber  = string.IsNullOrWhiteSpace(vm.PhoneNumber) ? null : vm.PhoneNumber.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password, workFactor: 12),
            Role         = vm.Role,
            IsActive     = true,
            CreatedAt    = DateTime.Now
        });

        await _db.SaveChangesAsync();
    }

    public async Task<EditUserViewModel?> GetEditViewModelAsync(int userId)
    {
        var user = await _db.AppUsers.FindAsync(userId);
        if (user is null) return null;

        return new EditUserViewModel
        {
            UserId      = user.UserId,
            Username    = user.Username,
            FullName    = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role        = user.Role
        };
    }

    public async Task UpdateUserAsync(EditUserViewModel vm, int currentUserId)
    {
        // BR: Manager không thể tự hạ vai trò của chính mình (sẽ mất quyền truy cập trang này)
        if (vm.UserId == currentUserId && vm.Role != UserRole.Manager)
            throw new InvalidOperationException(
                "Bạn không thể tự hạ vai trò của chính mình xuống Staff.");

        var user = await _db.AppUsers.FindAsync(vm.UserId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản.");

        user.FullName    = vm.FullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(vm.PhoneNumber) ? null : vm.PhoneNumber.Trim();
        user.Role        = vm.Role;

        await _db.SaveChangesAsync();
    }

    public async Task<ResetPasswordViewModel?> GetResetViewModelAsync(int userId)
    {
        var user = await _db.AppUsers.FindAsync(userId);
        if (user is null) return null;

        return new ResetPasswordViewModel
        {
            UserId   = user.UserId,
            FullName = user.FullName,
            Username = user.Username
        };
    }

    public async Task ResetPasswordAsync(int userId, string newPassword)
    {
        var user = await _db.AppUsers.FindAsync(userId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(
            newPassword, workFactor: 12);

        await _db.SaveChangesAsync();
    }

    public async Task ToggleActiveAsync(int userId, int currentUserId)
    {
        // BR: Manager không thể disable chính mình
        if (userId == currentUserId)
            throw new InvalidOperationException(
                "Bạn không thể tự vô hiệu hoá tài khoản của chính mình.");

        var user = await _db.AppUsers.FindAsync(userId)
            ?? throw new KeyNotFoundException("Không tìm thấy tài khoản.");

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
    }
}