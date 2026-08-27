namespace FujiReserve.Web.Helpers;

public static class SlotHelper
{
    /// <summary>
    /// Sinh danh sách time slot cách nhau 15 phút trong khung giờ mở cửa.
    /// BR-13: slot cố định mỗi 15 phút, 08:00 – 23:00.
    /// BR-01: loại bỏ slot trong vòng 1 tiếng tới nếu đặt cho hôm nay.
    /// </summary>
    public static List<TimeOnly> GenerateSlots(
        TimeOnly open,
        TimeOnly close,
        DateOnly bookingDate,
        int intervalMinutes = 15)
    {
        var slots  = new List<TimeOnly>();
        var cursor = open;
        var now    = DateTime.Now;

        // Booking cuối cùng phải kết thúc trước giờ đóng cửa (BR-02: mỗi booking 2 tiếng)
        var lastSlot = close.AddHours(-2);

        while (cursor <= lastSlot)
        {
            // BR-01: tối thiểu trước 1 tiếng
            var slotDateTime = bookingDate.ToDateTime(cursor);
            if (slotDateTime >= now.AddHours(1))
                slots.Add(cursor);

            cursor = cursor.AddMinutes(intervalMinutes);
        }

        return slots;
    }
}