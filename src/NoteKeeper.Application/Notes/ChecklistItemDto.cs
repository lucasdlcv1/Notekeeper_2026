namespace NoteKeeper.Application.Notes;

public sealed record ChecklistItemDto(
    int Id,
    string Texto,
    bool Concluido,
    int Ordem);
