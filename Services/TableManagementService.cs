using FujiReserve.Web.Data;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Manager;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Services;

public class TableManagementService : ITableManagementService
{
    private readonly FujiReserveDbContext _db;

    public TableManagementService(FujiReserveDbContext db)
    {
        _db = db;
    }

    public async Task<TableManagementViewModel> GetAllTablesAsync()
    {
        // Lấy TableId đang có booking active
        var activeTableIds = await _db.BookingTables
            .Where(bt =>
                bt.Booking.Status == BookingStatus.Confirmed ||
                bt.Booking.Status == BookingStatus.Seated)
            .Select(bt => bt.TableId)
            .Distinct()
            .ToListAsync();

        var tables = await _db.Tables
            .OrderBy(t => t.Floor)
            .ThenBy(t => t.DisplayOrder)
            .ThenBy(t => t.TableName)
            .Select(t => new TableRowDto
            {
                TableId          = t.TableId,
                TableName        = t.TableName,
                Capacity         = t.Capacity,
                Floor            = t.Floor,
                Status           = t.Status,
                IsActive         = t.IsActive,
                HasActiveBooking = activeTableIds.Contains(t.TableId)
            })
            .ToListAsync();

        return new TableManagementViewModel
        {
            Tables           = tables,
            TotalActive      = tables.Count(t => t.IsActive && t.Status != TableStatus.Maintenance),
            TotalMaintenance = tables.Count(t => t.Status == TableStatus.Maintenance),
            TotalInactive    = tables.Count(t => !t.IsActive)
        };
    }

    public async Task<TableEditViewModel?> GetEditViewModelAsync(int tableId)
    {
        var t = await _db.Tables.FindAsync(tableId);
        if (t is null) return null;

        return new TableEditViewModel
        {
            TableId   = t.TableId,
            TableName = t.TableName,
            Capacity  = t.Capacity,
            Floor     = t.Floor
        };
    }

    public async Task CreateTableAsync(TableEditViewModel vm)
    {
        // Guard: tên bàn không được trùng
        var exists = await _db.Tables
            .AnyAsync(t => t.TableName == vm.TableName.Trim());
        if (exists)
            throw new InvalidOperationException(
                $"Tên bàn '{vm.TableName}' đã tồn tại.");

        var maxOrder = await _db.Tables
            .Where(t => t.Floor == vm.Floor)
            .Select(t => (int?)t.DisplayOrder)
            .MaxAsync() ?? 0;

        _db.Tables.Add(new Table
        {
            TableName    = vm.TableName.Trim(),
            Capacity     = vm.Capacity,
            Floor        = vm.Floor,
            DisplayOrder = maxOrder + 1,
            Status       = TableStatus.Available,
            IsActive     = true
        });
        await _db.SaveChangesAsync();
    }

    public async Task UpdateTableAsync(TableEditViewModel vm)
    {
        var table = await _db.Tables.FindAsync(vm.TableId)
            ?? throw new KeyNotFoundException("Không tìm thấy bàn.");

        // Guard: tên bàn không được trùng với bàn khác
        var duplicate = await _db.Tables
            .AnyAsync(t => t.TableName == vm.TableName.Trim()
                        && t.TableId  != vm.TableId);
        if (duplicate)
            throw new InvalidOperationException(
                $"Tên bàn '{vm.TableName}' đã được dùng bởi bàn khác.");

        // Guard: không cho giảm Capacity xuống dưới PartySize của booking
        // Confirmed/Seated đang còn hiệu lực trên bàn này (tránh dữ liệu vô lý:
        // booking 6 khách còn nằm trên bàn vừa bị sửa xuống 2 chỗ).
        if (vm.Capacity < table.Capacity)
        {
            var conflict = await _db.BookingTables
                .Where(bt =>
                    bt.TableId == vm.TableId &&
                    (bt.Booking.Status == BookingStatus.Confirmed ||
                     bt.Booking.Status == BookingStatus.Seated) &&
                    bt.Booking.PartySize > vm.Capacity)
                .Select(bt => bt.Booking)
                .FirstOrDefaultAsync();

            if (conflict is not null)
                throw new InvalidOperationException(
                    $"Không thể giảm sức chứa xuống {vm.Capacity}: booking #{conflict.BookingId:D6} " +
                    $"({conflict.GuestName}, {conflict.PartySize} khách) đang giữ bàn này.");
        }

        table.TableName = vm.TableName.Trim();
        table.Capacity  = vm.Capacity;
        table.Floor     = vm.Floor;
        await _db.SaveChangesAsync();
    }

    public async Task ToggleMaintenanceAsync(int tableId)
    {
        var table = await _db.Tables.FindAsync(tableId)
            ?? throw new KeyNotFoundException("Không tìm thấy bàn.");

        // Không cho bật maintenance khi bàn đang có booking Confirmed/Seated
        // (check trực tiếp, không dựa Table.Status vì field này chỉ phản ánh
        // đúng trong ngưỡng 2 tiếng tới — xem RefreshTableStatusAsync).
        var hasActive = await _db.BookingTables
            .AnyAsync(bt =>
                bt.TableId == tableId &&
                (bt.Booking.Status == BookingStatus.Confirmed ||
                 bt.Booking.Status == BookingStatus.Seated));
        if (hasActive)
            throw new InvalidOperationException(
                "Không thể set bảo trì khi bàn đang có booking active.");

        table.Status = table.Status == TableStatus.Maintenance
            ? TableStatus.Available
            : TableStatus.Maintenance;

        await _db.SaveChangesAsync();
    }

    public async Task ToggleActiveAsync(int tableId)
    {
        var table = await _db.Tables.FindAsync(tableId)
            ?? throw new KeyNotFoundException("Không tìm thấy bàn.");

        // Không cho deactivate khi bàn đang có booking active
        if (table.IsActive)
        {
            var hasActive = await _db.BookingTables
                .AnyAsync(bt =>
                    bt.TableId == tableId &&
                    (bt.Booking.Status == BookingStatus.Confirmed ||
                     bt.Booking.Status == BookingStatus.Seated));
            if (hasActive)
                throw new InvalidOperationException(
                    "Không thể ẩn bàn đang có booking active.");
        }

        table.IsActive = !table.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteTableAsync(int tableId)
    {
        var table = await _db.Tables.FindAsync(tableId)
            ?? throw new KeyNotFoundException("Không tìm thấy bàn.");

        // Bàn đã từng gắn với booking (kể cả đã checkout/huỷ) thì không xoá
        // cứng được — xoá sẽ làm mất lịch sử. Dùng nút "Ẩn" thay vì xoá.
        var hasBookingHistory = await _db.BookingTables
            .AnyAsync(bt => bt.TableId == tableId);
        if (hasBookingHistory)
            throw new InvalidOperationException(
                $"Bàn {table.TableName} đã có lịch sử đặt bàn, không thể xoá. " +
                "Dùng nút ẩn bàn nếu muốn ngừng sử dụng.");

        _db.Tables.Remove(table);
        await _db.SaveChangesAsync();
    }

    public async Task ReorderTablesAsync(int floor, List<int> orderedTableIds)
    {
        var tables = await _db.Tables
            .Where(t => t.Floor == floor && orderedTableIds.Contains(t.TableId))
            .ToListAsync();

        for (int i = 0; i < orderedTableIds.Count; i++)
        {
            var table = tables.FirstOrDefault(t => t.TableId == orderedTableIds[i]);
            if (table is not null) table.DisplayOrder = i;
        }

        await _db.SaveChangesAsync();
    }
}