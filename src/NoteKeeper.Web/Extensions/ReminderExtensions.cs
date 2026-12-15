namespace NoteKeeper.Web.Extensions;

public static class ReminderExtensions
{
    public static string ToReminderDisplayText(this int minutosAntes) => minutosAntes switch
    {
        5 => "5 min antes",
        15 => "15 min antes",
        30 => "30 min antes",
        60 => "1 hora antes",
        1440 => "1 dia antes",
        _ => string.Empty
    };
}
