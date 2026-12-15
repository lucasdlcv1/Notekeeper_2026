namespace NoteKeeper.Web.Models.Reminders;

public sealed record ReminderViewModel(
    int Id,
    string? Titulo,
    string DataEvento,
    string? HoraEvento,
    int AvisoMinutosAntes,
    string EditUrl,
    string DayUrl);
