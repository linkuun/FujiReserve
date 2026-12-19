namespace FujiReserve.Web.Models.ViewModels.Shared;

/// <summary>Dữ liệu cho card vòng tròn lớn (Views/Shared/_RingCard.cshtml).</summary>
public class RingCardViewModel
{
    public string Title { get; set; } = string.Empty;

    /// <summary>0–100: phần cung tô màu.</summary>
    public double Percent { get; set; }

    /// <summary>Màu cung (CSS color hoặc var(--...)).</summary>
    public string Color { get; set; } = "var(--fuji-success-dark)";

    /// <summary>Màu phần còn lại của vòng.</summary>
    public string TrackColor { get; set; } = "var(--fuji-gray-200)";

    /// <summary>Chữ lớn ở tâm vòng (vd. "42,9%").</summary>
    public string CenterBig { get; set; } = string.Empty;

    /// <summary>Chữ nhỏ dưới chữ lớn (vd. "9 / 21 booking").</summary>
    public string CenterSmall { get; set; } = string.Empty;

    public List<RingLegendItem> Legend { get; set; } = [];
}

public class RingLegendItem
{
    public RingLegendItem(string text, string color)
    {
        Text = text;
        Color = color;
    }

    public string Text { get; set; }
    public string Color { get; set; }
}
