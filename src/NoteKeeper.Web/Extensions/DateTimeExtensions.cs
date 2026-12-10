namespace NoteKeeper.Web.Extensions;

public static class DateTimeExtensions
{
    public static DateTime ToLocalTimeFromUtc(this DateTime value)
    {
        DateTime utc = value.Kind == DateTimeKind.Utc
            ? value
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        return utc.ToLocalTime();
    }
}
