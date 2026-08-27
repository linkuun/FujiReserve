using FujiReserve.Web.Models.Entities;

namespace FujiReserve.Web.Helpers;

public static class TableSuggestionHelper
{
    /// <summary>
    /// BR-05: Ưu tiên 1 bàn đủ chứa → nếu không có mới gộp 2 bàn.
    /// Chỉ gộp bàn cùng tầng.
    /// </summary>
    public static TableSuggestion? Suggest(
        List<Table> availableTables,
        int partySize)
    {
        // Option A: tìm 1 bàn đủ chứa, ưu tiên bàn có capacity nhỏ nhất
        // (tránh lãng phí chỗ ngồi)
        var single = availableTables
            .Where(t => t.Capacity >= partySize)
            .OrderBy(t => t.Capacity)
            .FirstOrDefault();

        if (single is not null)
            return new TableSuggestion
            {
                PrimaryTable   = single,
                SecondaryTable = null,
                TotalCapacity  = single.Capacity
            };

        // Option B: gộp 2 bàn cùng tầng có tổng capacity đủ chứa
        foreach (var floor in new[] { 1, 2 })
        {
            var floorTables = availableTables
                .Where(t => t.Floor == floor)
                .OrderByDescending(t => t.Capacity)
                .ToList();

            for (int i = 0; i < floorTables.Count; i++)
            {
                for (int j = i + 1; j < floorTables.Count; j++)
                {
                    var total = floorTables[i].Capacity + floorTables[j].Capacity;
                    if (total >= partySize)
                    {
                        return new TableSuggestion
                        {
                            PrimaryTable   = floorTables[i],
                            SecondaryTable = floorTables[j],
                            TotalCapacity  = total
                        };
                    }
                }
            }
        }

        return null; // Không còn chỗ
    }
}

public class TableSuggestion
{
    public Table  PrimaryTable   { get; set; } = null!;
    public Table? SecondaryTable { get; set; }
    public int    TotalCapacity  { get; set; }
    public bool   IsMerged       => SecondaryTable is not null;
}