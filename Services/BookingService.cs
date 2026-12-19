using FujiReserve.Web.Data;
using FujiReserve.Web.Helpers;
using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.Enums;
using FujiReserve.Web.Models.ViewModels.Public;
using FujiReserve.Web.Models.ViewModels.Staff;
using FujiReserve.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace FujiReserve.Web.Services;

public class BookingService : IBookingService
{
    private readonly FujiReserveDbContext  _db;
    private readonly INotificationService  _notification;

    public BookingService(
        FujiReserveDbContext db,
        INotificationService notification)
    {
        _db           = db;
        _notification = notification;
    }

    // ════════════════════════════════════════════
    // PUBLIC (GUEST)
    // ════════════════════════════════════════════

    public async Task<List<Table>> GetAvailableTablesAsync(
        DateTime bookingTime, int partySize)
    {
        var endTime = BookingTimeHelper.GetDefaultEndTime(bookingTime);
    
        // Tìm các bàn có booking Confirmed/Seated GIAO với khung giờ mới
        // Dùng EndTime thực tế của từng booking hiện có, không hard-code +2h
        var occupiedTableIds = await _db.BookingTables
            .Where(bt =>
                bt.Booking.Status == BookingStatus.Confirmed ||
                bt.Booking.Status == BookingStatus.Seated)
            .Where(bt =>
                bt.Booking.BookingTime < endTime &&
                bt.Booking.EndTime     > bookingTime)   // overlap check
            .Select(bt => bt.TableId)
            .Distinct()
            .ToListAsync();
    
        return await _db.Tables
            .Where(t =>
                t.IsActive &&
                t.Status != TableStatus.Maintenance &&
                !occupiedTableIds.Contains(t.TableId))
            .OrderBy(t => t.Floor)
            .ThenBy(t => t.Capacity)
            .ToListAsync();
    }

    public async Task<int> CreateOnlineBookingAsync(BookingFormViewModel vm)
    {
        var bookingTime = vm.BookingDate.ToDateTime(vm.BookingSlot);
        var endTime     = BookingTimeHelper.GetDefaultEndTime(bookingTime);
        var now         = DateTime.Now;
    
        if (bookingTime < now.AddHours(1))
            throw new InvalidOperationException("Phải đặt bàn trước ít nhất 1 tiếng.");
        if (bookingTime > now.AddDays(30))
            throw new InvalidOperationException("Chỉ có thể đặt bàn trước tối đa 30 ngày.");
    
        var available = await GetAvailableTablesAsync(bookingTime, vm.PartySize);
        if (!available.Any())
            throw new InvalidOperationException("Không còn bàn trống cho khung giờ này.");
    
        var suggestion = TableSuggestionHelper.Suggest(available, vm.PartySize);
        if (suggestion is null)
            throw new InvalidOperationException("Không đủ chỗ ngồi cho số khách yêu cầu.");
    
        var booking = new Booking
        {
            TableId         = suggestion.PrimaryTable.TableId,
            CreatedByUserId = null,
            GuestName       = vm.GuestName.Trim(),
            GuestPhone      = vm.GuestPhone.Trim(),
            GuestEmail      = vm.GuestEmail?.Trim(),
            BookingTime     = bookingTime,
            EndTime         = endTime,              // ← MỚI: set EndTime mặc định
            PartySize       = vm.PartySize,
            Status          = BookingStatus.Confirmed,
            BookingType     = BookingType.Online,
            Notes           = vm.Notes?.Trim(),
            CreatedAt       = now
        };
    
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
    
        var bookingTables = new List<BookingTable>
        {
            new() { BookingId = booking.BookingId, TableId = suggestion.PrimaryTable.TableId, IsPrimary = true }
        };
        if (suggestion.IsMerged)
            bookingTables.Add(new BookingTable
            {
                BookingId = booking.BookingId,
                TableId   = suggestion.SecondaryTable!.TableId,
                IsPrimary = false
            });
    
        _db.BookingTables.AddRange(bookingTables);
        await _db.SaveChangesAsync();

        var tableIdsToRefresh = suggestion.IsMerged
            ? new[] { suggestion.PrimaryTable.TableId, suggestion.SecondaryTable!.TableId }
            : new[] { suggestion.PrimaryTable.TableId };
        await RefreshTableStatusAsync(tableIdsToRefresh);
    
        // UC-21: Gửi SMS xác nhận ngay – BR-07, BR-14
        var tableNames = suggestion.IsMerged
            ? $"{suggestion.PrimaryTable.TableName} + {suggestion.SecondaryTable!.TableName}"
            : suggestion.PrimaryTable.TableName;
    
        try
        {
            await _notification.SendBookingConfirmationAsync(
                bookingId:   booking.BookingId,
                guestName:   booking.GuestName,
                guestPhone:  booking.GuestPhone,
                guestEmail:  booking.GuestEmail,
                bookingTime: booking.BookingTime,
                partySize:   booking.PartySize,
                tableNames:  tableNames);
        }
        catch
        {
            // Notification failure không ảnh hưởng booking
        }
    
        return booking.BookingId;
    }

    public async Task<BookingConfirmationViewModel?> GetConfirmationAsync(int bookingId)
    {
        var booking = await _db.Bookings
            .Include(b => b.BookingTables).ThenInclude(bt => bt.Table)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking is null) return null;

        var phone  = booking.GuestPhone;
        var masked = phone.Length >= 7
            ? phone[..3] + "***" + phone[^3..] : phone;

        var smsSent = await _db.NotificationLogs.AnyAsync(n =>
            n.BookingId  == bookingId &&
            n.Channel    == "SMS"     &&
            n.NotifType  == "Confirm" &&
            n.Status     == "Sent");

        return new BookingConfirmationViewModel
        {
            BookingId   = booking.BookingId,
            GuestName   = booking.GuestName,
            GuestPhone  = masked,
            BookingTime = booking.BookingTime,
            PartySize   = booking.PartySize,
            TableNames  = booking.BookingTables
                .OrderByDescending(bt => bt.IsPrimary)
                .Select(bt => bt.Table.TableName).ToList(),
            SmsSent  = smsSent,
            IsMerged = booking.BookingTables.Count > 1
        };
    }

    // ════════════════════════════════════════════
    // STAFF – LIST & DETAIL
    // ════════════════════════════════════════════

    public async Task<BookingListViewModel> GetBookingListAsync(
        DateOnly date, string? status, string? search)
    {
        var from = date.ToDateTime(TimeOnly.MinValue);
        var to   = date.ToDateTime(TimeOnly.MaxValue);

        var query = _db.Bookings
            .Include(b => b.Table)
            .Where(b => b.BookingTime >= from && b.BookingTime <= to)
            .AsQueryable();

        // Status filter
        if (!string.IsNullOrEmpty(status) &&
            Enum.TryParse<BookingStatus>(status, out var statusEnum))
            query = query.Where(b => b.Status == statusEnum);

        // Search by name or phone
        if (!string.IsNullOrEmpty(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(b =>
                b.GuestName.ToLower().Contains(s) ||
                b.GuestPhone.Contains(s));
        }

        var total = await query.CountAsync();

        var rows = await query
            .OrderBy(b => b.BookingTime)
            .Select(b => new BookingRowDto
            {
                BookingId   = b.BookingId,
                GuestName   = b.GuestName,
                GuestPhone  = b.GuestPhone,
                BookingTime = b.BookingTime,
                PartySize   = b.PartySize,
                TableName   = b.Table.TableName,
                Status      = b.Status,
                BookingType = b.BookingType,
                Notes       = b.Notes,
                CreatedAt   = b.CreatedAt
            })
            .ToListAsync();

        return new BookingListViewModel
        {
            Date         = date,
            StatusFilter = status,
            SearchTerm   = search,
            Bookings     = rows,
            TotalCount   = total
        };
    }

    public async Task<BookingDetailViewModel?> GetBookingDetailAsync(int bookingId)
    {
        var b = await _db.Bookings
            .Include(b => b.BookingTables).ThenInclude(bt => bt.Table)
            .Include(b => b.CreatedByUser)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (b is null) return null;

        return new BookingDetailViewModel
        {
            BookingId     = b.BookingId,
            GuestName     = b.GuestName,
            GuestPhone    = b.GuestPhone,
            GuestEmail    = b.GuestEmail,
            BookingTime   = b.BookingTime,
            EndTime       = b.EndTime,    
            PartySize     = b.PartySize,
            Status        = b.Status,
            BookingType   = b.BookingType,
            Notes         = b.Notes,
            CancelReason  = b.CancelReason,
            SeatedAt      = b.SeatedAt,
            CheckedOutAt  = b.CheckedOutAt,
            CreatedAt     = b.CreatedAt,
            CreatedByName = b.CreatedByUser?.FullName,
            AssignedTables = b.BookingTables
                .OrderByDescending(bt => bt.IsPrimary)
                .Select(bt => new AssignedTableDto
                {
                    TableId   = bt.TableId,
                    TableName = bt.Table.TableName,
                    Capacity  = bt.Table.Capacity,
                    Floor     = bt.Table.Floor,
                    IsPrimary = bt.IsPrimary
                }).ToList()
        };
    }

    // ════════════════════════════════════════════
    // TABLE STATUS SYNC
    // ════════════════════════════════════════════

    /// Tính lại Status của các bàn dựa trên booking thực tế đang giữ chỗ:
    /// đang có khách (Seated) > có Confirmed sắp tới trong 2 tiếng (Reserved)
    /// > không có gì (Available). Bỏ qua bàn đang Maintenance vì đó là
    /// Manager tự set tay, hàm này không được ghi đè lên.
    public async Task RefreshTableStatusAsync(IEnumerable<int> tableIds)
    {
        var ids = tableIds.Distinct().ToList();
        if (ids.Count == 0) return;

        var now           = DateTime.Now;
        var soonThreshold = now.AddHours(2); // đồng bộ ngưỡng "sắp tới" với Booking Board

        var seatedTableIds = await _db.BookingTables
            .Where(bt => ids.Contains(bt.TableId) &&
                         bt.Booking.Status == BookingStatus.Seated)
            .Select(bt => bt.TableId)
            .Distinct()
            .ToListAsync();

        var reservedTableIds = await _db.BookingTables
            .Where(bt =>
                ids.Contains(bt.TableId) &&
                bt.Booking.Status == BookingStatus.Confirmed &&
                bt.Booking.BookingTime <= soonThreshold &&
                bt.Booking.EndTime     >  now)
            .Select(bt => bt.TableId)
            .Distinct()
            .ToListAsync();

        var tables = await _db.Tables
            .Where(t => ids.Contains(t.TableId) && t.Status != TableStatus.Maintenance)
            .ToListAsync();

        foreach (var t in tables)
        {
            t.Status = seatedTableIds.Contains(t.TableId)   ? TableStatus.Seated
                      : reservedTableIds.Contains(t.TableId) ? TableStatus.Reserved
                      : TableStatus.Available;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<BookingCreateViewModel> GetStaffCreateViewModelAsync(
        DateOnly? date, TimeOnly? slot, int partySize)
    {
        var info        = await _db.RestaurantInfos.FirstOrDefaultAsync(r => r.InfoId == 1);
        var bookingDate = date ?? DateOnly.FromDateTime(DateTime.Today);

        var slots = SlotHelper.GenerateSlots(
            open:        info?.OpenTime  ?? new TimeOnly(8, 0),
            close:       info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate: bookingDate);

        var bookingSlot        = slot ?? slots.FirstOrDefault();
        var effectivePartySize = partySize > 0 ? partySize : 2;

        return new BookingCreateViewModel
        {
            BookingDate = bookingDate,
            BookingSlot = bookingSlot,
            PartySize   = effectivePartySize,
            AvailableSlots  = slots
        };
    }

    public async Task<int> CreateStaffBookingAsync(
        BookingCreateViewModel vm, int createdByUserId)
    {
        var bookingTime = vm.BookingDate.ToDateTime(vm.BookingSlot);
        var endTime     = BookingTimeHelper.GetDefaultEndTime(bookingTime);
        var now         = DateTime.Now;

        if (bookingTime < now.AddHours(1))
            throw new InvalidOperationException("Phải đặt bàn trước ít nhất 1 tiếng.");
        if (bookingTime > now.AddDays(30))
            throw new InvalidOperationException("Chỉ có thể đặt bàn trước tối đa 30 ngày.");

        // Tự động gợi ý bàn (kể cả ghép bàn nếu đông khách) — y hệt luồng
        // Public CreateOnlineBookingAsync, không cho Staff tự chọn bàn tay.
        var available = await GetAvailableTablesAsync(bookingTime, vm.PartySize);
        if (!available.Any())
            throw new InvalidOperationException("Không còn bàn trống cho khung giờ này.");

        var suggestion = TableSuggestionHelper.Suggest(available, vm.PartySize);
        if (suggestion is null)
            throw new InvalidOperationException("Không đủ chỗ ngồi cho số khách yêu cầu.");

        var booking = new Booking
        {
            TableId         = suggestion.PrimaryTable.TableId,
            CreatedByUserId = createdByUserId,
            GuestName       = vm.GuestName.Trim(),
            GuestPhone      = vm.GuestPhone.Trim(),
            GuestEmail      = vm.GuestEmail?.Trim(),
            BookingTime     = bookingTime,
            EndTime         = endTime,
            PartySize       = vm.PartySize,
            Status          = BookingStatus.Confirmed,
            BookingType     = BookingType.Online, // Staff đặt hộ (qua điện thoại) — vẫn là đặt trước
            Notes           = vm.Notes?.Trim(),
            CreatedAt       = now
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        var bookingTables = new List<BookingTable>
        {
            new() { BookingId = booking.BookingId, TableId = suggestion.PrimaryTable.TableId, IsPrimary = true }
        };
        if (suggestion.IsMerged)
            bookingTables.Add(new BookingTable
            {
                BookingId = booking.BookingId,
                TableId   = suggestion.SecondaryTable!.TableId,
                IsPrimary = false
            });

        _db.BookingTables.AddRange(bookingTables);
        await _db.SaveChangesAsync();

        var tableIdsToRefresh = suggestion.IsMerged
            ? new[] { suggestion.PrimaryTable.TableId, suggestion.SecondaryTable!.TableId }
            : new[] { suggestion.PrimaryTable.TableId };
        await RefreshTableStatusAsync(tableIdsToRefresh);

        return booking.BookingId;
    }

    // ════════════════════════════════════════════
    // STAFF – ACTIONS
    // ════════════════════════════════════════════

    public async Task SeatAsync(int bookingId)
    {
        var booking = await GetBookingOrThrowAsync(bookingId);

        if (booking.Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Chỉ có thể seat booking ở trạng thái Confirmed.");

        if (DateTime.Now < booking.BookingTime)
            throw new InvalidOperationException("Chưa đến giờ đặt của booking này.");

        booking.Status   = BookingStatus.Seated;
        booking.SeatedAt = DateTime.Now;

        // Cập nhật tất cả bàn liên quan → Seated
        var tableIds = await _db.BookingTables
            .Where(bt => bt.BookingId == bookingId)
            .Select(bt => bt.TableId)
            .ToListAsync();

        await _db.Tables
            .Where(t => tableIds.Contains(t.TableId))
            .ExecuteUpdateAsync(s =>
                s.SetProperty(t => t.Status, TableStatus.Seated));

        await _db.SaveChangesAsync();
    }

    public async Task CheckoutAsync(int bookingId)
    {
        var booking = await GetBookingOrThrowAsync(bookingId);

        if (booking.Status != BookingStatus.Seated)
            throw new InvalidOperationException("Chỉ có thể checkout booking ở trạng thái Seated.");

        // BR-15: checkout thủ công
        booking.Status       = BookingStatus.CheckedOut; // ← THÊM: trước đây thiếu dòng này,
                                                           //   booking bị kẹt ở Status=Seated mãi mãi
        booking.CheckedOutAt = DateTime.Now;

        var tableIds = await _db.BookingTables
            .Where(bt => bt.BookingId == bookingId)
            .Select(bt => bt.TableId)
            .ToListAsync();

        await _db.SaveChangesAsync();
        await RefreshTableStatusAsync(tableIds);
    }

    public async Task CancelAsync(int bookingId, string reason)
    {
        var booking = await GetBookingOrThrowAsync(bookingId);

        if (booking.Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Chỉ có thể huỷ booking ở trạng thái Confirmed.");

        booking.Status       = BookingStatus.Cancelled;
        booking.CancelReason = reason.Trim();

        var tableIds = await _db.BookingTables
            .Where(bt => bt.BookingId == bookingId)
            .Select(bt => bt.TableId)
            .ToListAsync();

        await _db.SaveChangesAsync();
        await RefreshTableStatusAsync(tableIds);
    }

    public async Task<BookingEditViewModel?> GetEditViewModelAsync(int bookingId)
    {
        var b = await _db.Bookings
            .Include(b => b.Table)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (b is null || b.Status != BookingStatus.Confirmed) return null;

        var info  = await _db.RestaurantInfos.FirstOrDefaultAsync(r => r.InfoId == 1);
        var slots = SlotHelper.GenerateSlots(
            open:        info?.OpenTime  ?? new TimeOnly(8, 0),
            close:       info?.CloseTime ?? new TimeOnly(23, 0),
            bookingDate: DateOnly.FromDateTime(b.BookingTime));

        var available = await GetAvailableTablesAsync(b.BookingTime, b.PartySize);
        // Luôn bao gồm bàn hiện tại trong danh sách
        if (!available.Any(t => t.TableId == b.TableId))
        {
            var current = await _db.Tables.FindAsync(b.TableId);
            if (current is not null) available.Insert(0, current);
        }

        return new BookingEditViewModel
        {
            BookingId   = b.BookingId,
            GuestName   = b.GuestName,
            GuestPhone  = b.GuestPhone,
            GuestEmail  = b.GuestEmail,
            BookingDate = DateOnly.FromDateTime(b.BookingTime),
            BookingSlot = TimeOnly.FromDateTime(b.BookingTime),
            PartySize   = b.PartySize,
            Notes       = b.Notes,
            TableId     = b.TableId,
            AvailableSlots  = slots,
            AvailableTables = available.Select(t => new TableOptionDto
            {
                TableId   = t.TableId,
                TableName = t.TableName,
                Capacity  = t.Capacity,
                Floor     = t.Floor
            }).ToList()
        };
    }

    public async Task UpdateBookingAsync(BookingEditViewModel vm)
    {
        var booking = await GetBookingOrThrowAsync(vm.BookingId);
 
        if (booking.Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Chỉ có thể chỉnh sửa booking Confirmed.");

        var targetTable = await _db.Tables.FindAsync(vm.TableId)
            ?? throw new InvalidOperationException("Không tìm thấy bàn.");

        // BR-XX: kiểm tra sức chứa bàn đích — áp dụng cả khi giữ nguyên bàn cũ
        // (trước đây chỉ AssignWalkInAsync check, Edit thì không, có thể gán
        // 8 khách vào bàn 2 chỗ).
        if (vm.PartySize > targetTable.Capacity)
            throw new InvalidOperationException(
                $"Số người ({vm.PartySize}) vượt quá sức chứa của bàn ({targetTable.Capacity}).");

        var newBookingTime = vm.BookingDate.ToDateTime(vm.BookingSlot);

        // BR-02: giữ nguyên thời lượng gốc khi đổi giờ bắt đầu,
        // trừ khi Staff đã chỉnh EndTime riêng qua ExtendTimeAsync
        var originalDuration = booking.EndTime - booking.BookingTime;
        var newEndTime       = newBookingTime.Add(originalDuration);

        // BR-19: kiểm tra trùng giờ với booking khác trên bàn đích
        // (cùng logic overlap đã dùng ở ExtendTimeAsync — trước đây UpdateBookingAsync
        // hoàn toàn không check, có thể tạo 2 booking cùng bàn cùng giờ).
        var conflict = await _db.BookingTables
            .Where(bt =>
                bt.TableId == vm.TableId &&
                bt.BookingId != vm.BookingId &&
                (bt.Booking.Status == BookingStatus.Confirmed ||
                 bt.Booking.Status == BookingStatus.Seated))
            .Where(bt =>
                bt.Booking.BookingTime < newEndTime &&
                bt.Booking.EndTime     > newBookingTime)
            .Select(bt => bt.Booking)
            .FirstOrDefaultAsync();

        if (conflict is not null)
            throw new InvalidOperationException(
                $"Khung giờ mới bị trùng với booking #{conflict.BookingId:D6} " +
                $"({conflict.BookingTime:HH:mm}–{conflict.EndTime:HH:mm}) trên bàn {targetTable.TableName}.");

        var oldTableIds = await _db.BookingTables
            .Where(bt => bt.BookingId == vm.BookingId)
            .Select(bt => bt.TableId)
            .ToListAsync();
 
        bool tableChanged = vm.TableId != booking.TableId;
        if (tableChanged)
        {
            var oldBTs = await _db.BookingTables
                .Where(bt => bt.BookingId == vm.BookingId)
                .ToListAsync();
            _db.BookingTables.RemoveRange(oldBTs);
 
            _db.BookingTables.Add(new BookingTable
            {
                BookingId = vm.BookingId,
                TableId   = vm.TableId,
                IsPrimary = true
            });
        }
 
        booking.GuestName   = vm.GuestName.Trim();
        booking.GuestPhone  = vm.GuestPhone.Trim();
        booking.GuestEmail  = vm.GuestEmail?.Trim();
        booking.BookingTime = newBookingTime;
        booking.EndTime     = newEndTime;        // ← DÒNG MỚI
        booking.PartySize   = vm.PartySize;
        booking.Notes       = vm.Notes?.Trim();
        booking.TableId     = vm.TableId;
 
        await _db.SaveChangesAsync();

        // Tính lại status cho bàn mới (và bàn cũ nếu đổi bàn) — thay vì
        // set thẳng Available/Reserved bất kể bàn đó còn booking khác không.
        var tablesToRefresh = tableChanged
            ? oldTableIds.Append(vm.TableId).Distinct()
            : new[] { vm.TableId };
        await RefreshTableStatusAsync(tablesToRefresh);
    }

    public async Task<int> AssignWalkInAsync(
        WalkInViewModel vm, int createdByUserId)
    {
        var table = await _db.Tables.FindAsync(vm.TableId)
            ?? throw new InvalidOperationException("Không tìm thấy bàn.");

        if (!table.IsActive || table.Status == TableStatus.Maintenance)
            throw new InvalidOperationException("Bàn này hiện không sử dụng được.");

        var now       = DateTime.Now;
        var walkInEnd = now.AddHours(2);

        // Kiểm tra trống theo thời gian thực — KHÔNG dùng Table.Status cache
        // (field đó có thể đang "Reserved" do 1 booking online còn xa
        // (vd. 3 ngày tới) dù bàn đang trống thật ngay lúc này — xem audit bug #2).
        var isOccupiedNow = await _db.BookingTables
            .AnyAsync(bt =>
                bt.TableId == vm.TableId &&
                (bt.Booking.Status == BookingStatus.Confirmed ||
                 bt.Booking.Status == BookingStatus.Seated) &&
                bt.Booking.BookingTime < walkInEnd &&
                bt.Booking.EndTime     > now);

        if (isOccupiedNow)
            throw new InvalidOperationException("Bàn này không còn trống.");

        if (vm.PartySize > table.Capacity)
            throw new InvalidOperationException(
                $"Số người ({vm.PartySize}) vượt quá sức chứa của bàn ({table.Capacity}).");
 
        // BR-16: Walk-in tạo Booking record, Status = Seated ngay
        // BR-02: mặc định 2 tiếng, luôn bắt đầu từ thời điểm hiện tại thực
        var booking = new Booking
        {
            TableId         = vm.TableId,
            CreatedByUserId = createdByUserId,
            GuestName       = string.IsNullOrWhiteSpace(vm.GuestName)
                                ? "Khách walk-in" : vm.GuestName.Trim(),
            GuestPhone      = string.IsNullOrWhiteSpace(vm.GuestPhone)
                                ? "—" : vm.GuestPhone.Trim(),
            BookingTime     = now,
            EndTime         = walkInEnd,
            PartySize       = vm.PartySize,
            Status          = BookingStatus.Seated,
            BookingType     = BookingType.WalkIn,
            SeatedAt        = now,
            CreatedAt       = now
        };
 
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
 
        _db.BookingTables.Add(new BookingTable
        {
            BookingId = booking.BookingId,
            TableId   = vm.TableId,
            IsPrimary = true
        });
 
        table.Status = TableStatus.Seated;
        await _db.SaveChangesAsync();
 
        return booking.BookingId;
    }

    public async Task<ExtendTimeViewModel?> GetExtendTimeViewModelAsync(int bookingId)
    {
        var b = await _db.Bookings.FindAsync(bookingId);
        if (b is null) return null;
        if (b.Status != BookingStatus.Confirmed && b.Status != BookingStatus.Seated)
            return null;
 
        return new ExtendTimeViewModel
        {
            BookingId      = b.BookingId,
            GuestName      = b.GuestName,
            BookingTime    = b.BookingTime,
            CurrentEndTime = b.EndTime,
            NewEndTime     = TimeOnly.FromDateTime(b.EndTime)
        };
    }
 
    public async Task ExtendTimeAsync(int bookingId, TimeOnly newEndTime)
    {
        var booking = await GetBookingOrThrowAsync(bookingId);
 
        if (booking.Status != BookingStatus.Confirmed &&
            booking.Status != BookingStatus.Seated)
            throw new InvalidOperationException(
                "Chỉ có thể sửa giờ kết thúc khi booking đang Confirmed hoặc Seated.");
 
        // Luôn lấy NGÀY của BookingTime làm gốc – không dựa vào
        // EndTime cũ (có thể đã sai lệch từ trước, gây cộng dồn lỗi).
        var bookingDate = booking.BookingTime.Date;
        var newEndDateTime = bookingDate.Add(newEndTime.ToTimeSpan());
 
        // Chỉ qua ngày hôm sau khi giờ mới RÕ RÀNG nhỏ hơn hoặc bằng
        // giờ bắt đầu trong cùng ngày (vd: đặt 23:30, sửa EndTime 01:00
        // → 01:00 cùng ngày < 23:30 → chắc chắn ý user là 01:00 hôm sau).
        if (newEndDateTime <= booking.BookingTime)
            newEndDateTime = newEndDateTime.AddDays(1);
 
        // Giới hạn hợp lý: không cho kéo dài quá 12 tiếng kể từ giờ bắt đầu
        // (chặn trường hợp lỗi logic tương tự lặp lại trong tương lai).
        if ((newEndDateTime - booking.BookingTime).TotalHours > 12)
            throw new InvalidOperationException(
                "Giờ kết thúc không được cách giờ bắt đầu quá 12 tiếng.");
 
        // BR-19: Validate chồng giờ với booking khác cùng bàn
        var tableIds = await _db.BookingTables
            .Where(bt => bt.BookingId == bookingId)
            .Select(bt => bt.TableId)
            .ToListAsync();
 
        var conflict = await _db.BookingTables
            .Where(bt =>
                tableIds.Contains(bt.TableId) &&
                bt.BookingId != bookingId &&
                (bt.Booking.Status == BookingStatus.Confirmed ||
                 bt.Booking.Status == BookingStatus.Seated))
            .Where(bt =>
                bt.Booking.BookingTime < newEndDateTime &&
                bt.Booking.EndTime     > booking.BookingTime)
            .Select(bt => bt.Booking)
            .FirstOrDefaultAsync();
 
        if (conflict is not null)
            throw new InvalidOperationException(
                $"Khung giờ mới bị trùng với booking #{conflict.BookingId:D6} " +
                $"({conflict.BookingTime:HH:mm}–{conflict.EndTime:HH:mm}) trên cùng bàn.");
 
        booking.EndTime = newEndDateTime;
        await _db.SaveChangesAsync();
    }

    public async Task<BookingBoardViewModel> GetBookingBoardAsync(
        DateOnly date, string? search)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd   = date.ToDateTime(TimeOnly.MaxValue);
        var now      = DateTime.Now;
        var twoHoursLater = now.AddHours(2);
 
        var query = _db.Bookings
            .Include(b => b.BookingTables)
                .ThenInclude(bt => bt.Table)
            .Where(b => b.BookingTime >= dayStart && b.BookingTime <= dayEnd)
            .AsQueryable();
 
        if (!string.IsNullOrEmpty(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(b =>
                b.GuestName.ToLower().Contains(s) ||
                b.GuestPhone.Contains(s));
        }
 
        var rawBookings = await query
            .OrderBy(b => b.BookingTime)
            .ToListAsync();

        var all = rawBookings.Select(b => new BookingCardDto
        {
            BookingId   = b.BookingId,
            GuestName   = b.GuestName,
            GuestPhone  = b.GuestPhone,
            BookingTime = b.BookingTime,
            EndTime     = b.EndTime,
            PartySize   = b.PartySize,
            TableName   = string.Join(" + ", b.BookingTables
                                .OrderByDescending(bt => bt.IsPrimary)
                                .Select(bt => bt.Table.TableName)),
            Status      = b.Status,
            BookingType = b.BookingType,
            Notes       = b.Notes,
            SeatedAt    = b.SeatedAt,
            CancelReason = b.CancelReason
        }).ToList();
 
        var vm = new BookingBoardViewModel
        {
            Date       = date,
            SearchTerm = search
        };
 
        foreach (var b in all)
        {
            switch (b.Status)
            {
                case BookingStatus.Confirmed:
                    if (b.BookingTime <= twoHoursLater)
                        vm.Upcoming.Add(b);
                    else
                        vm.PreOrdered.Add(b);
                    break;
 
                case BookingStatus.Seated:
                    vm.Seated.Add(b);
                    break;
 
                case BookingStatus.CheckedOut:
                    vm.CheckedOut.Add(b);
                    break;
 
                case BookingStatus.NoShow:
                    vm.NoShow.Add(b);
                    break;
 
                case BookingStatus.Cancelled:
                    vm.Cancelled.Add(b);
                    break;
            }
        }
 
        return vm;
    }

    // ── Private helper ─────────────────────────────────────
    private async Task<Booking> GetBookingOrThrowAsync(int bookingId)
    {
        var booking = await _db.Bookings.FindAsync(bookingId);
        if (booking is null)
            throw new KeyNotFoundException($"Không tìm thấy booking #{bookingId}");
        return booking;
    }
}