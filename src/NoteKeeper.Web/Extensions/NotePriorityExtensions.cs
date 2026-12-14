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
}
