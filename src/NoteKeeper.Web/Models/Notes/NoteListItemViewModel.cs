using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Web.Models.Notes;

public sealed record NoteListItemViewModel(
    int Id,
    string? Titulo,
    NotePriority Prioridade,
    DateTime CriadoEm,
    IReadOnlyList<CategoryOptionViewModel> Categorias);
