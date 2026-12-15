using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Web.Extensions;

public static class NotePriorityExtensions
{
    public static string ToDisplayName(this NotePriority prioridade) => prioridade switch
    {
        NotePriority.Baixa => "Baixa",
        NotePriority.Media => "Média",
        NotePriority.Alta => "Alta",
        _ => prioridade.ToString()
    };

    public static string ToBadgeCssClass(this NotePriority prioridade) => prioridade switch
    {
        NotePriority.Baixa => "text-bg-secondary",
        NotePriority.Media => "text-bg-warning",
        NotePriority.Alta => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    public static string ToPostItCssClass(this NotePriority prioridade) => prioridade switch
    {
        NotePriority.Baixa => "postit-baixa",
        NotePriority.Media => "postit-media",
        NotePriority.Alta => "postit-alta",
        _ => "postit-media"
    };

    public static string ToCalendarCssClass(this NotePriority prioridade) => prioridade switch
    {
        NotePriority.Baixa => "calendar-note-baixa",
        NotePriority.Media => "calendar-note-media",
        NotePriority.Alta => "calendar-note-alta",
        _ => "calendar-note-media"
    };
}
