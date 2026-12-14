namespace NoteKeeper.Web.Models.Notes;

public sealed record ChecklistItemViewModel(
    int Id,
    string Texto,
    bool Concluido);
