namespace FujiReserve.Web.Models;

/// <summary>
/// Bind từ appsettings.json section "Notification".
/// </summary>
public class NotificationOptions
{
    public const string Section = "Notification";

    public string  Provider        { get; set; } = "Mock";   // "Mock" | "Esms" | "Twilio"
    public string  SmsApiKey       { get; set; } = string.Empty;
    public string  SmsApiSecret    { get; set; } = string.Empty;
    public string  SmsBrandName    { get; set; } = "FujiRes";
    public string  SmsSandbox      { get; set; } = "1";       // ESMS sandbox mode
    public string  EmailFrom       { get; set; } = string.Empty;
    public string  EmailFromName   { get; set; } = "Fuji Restaurant";
    public bool    LogToConsole    { get; set; } = true;
}