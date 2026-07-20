namespace NbaBettingCheatSheet.Application.Helpers;

public static class GameDateHelper
{
    public const string EasternTimeZoneId = "America/New_York";

    public static TimeZoneInfo GetEasternTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(EasternTimeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        }
    }

    public static DateOnly GetTodayInEastern()
    {
        var eastern = GetEasternTimeZone();
        var nowEastern = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, eastern);
        return DateOnly.FromDateTime(nowEastern);
    }

    public static (DateTime StartUtc, DateTime EndUtc) GetUtcRangeForEasternDate(DateOnly date)
    {
        var eastern = GetEasternTimeZone();
        var startLocal = date.ToDateTime(TimeOnly.MinValue);
        var endLocal = date.ToDateTime(new TimeOnly(23, 59, 59));

        var startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, eastern);
        var endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, eastern);

        return (startUtc, endUtc);
    }
}
