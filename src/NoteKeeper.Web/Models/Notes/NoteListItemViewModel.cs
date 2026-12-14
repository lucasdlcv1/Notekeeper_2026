using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Web.Models.Notes;

public sealed record NoteListItemViewModel(
    int Id,
    string? Titulo,
    string? Descricao,
    NotePriority Prioridade,
    DateTime CriadoEm,
    IReadOnlyList<CategoryOptionViewModel> Categorias,
    IReadOnlyList<ChecklistItemViewModel> Checklist)
{
    public int TotalItens => Checklist.Count;

    public int TotalConcluidos => Checklist.Count(item => item.Concluido);

    public int PercentualConcluido => TotalItens == 0
        ? 0
        : (int)Math.Round(
            100d * TotalConcluidos / TotalItens,
            MidpointRounding.AwayFromZero);

    public bool TemChecklist => TotalItens > 0;
}
