using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Application.Notes;

public sealed class NoteInput
{
    public string? Titulo { get; set; }

    public string? Descricao { get; set; }

    public NotePriority Prioridade { get; set; } = NotePriority.Media;

    public DateOnly? DataEvento { get; set; }

    public TimeOnly? HoraEvento { get; set; }

    public int? AvisoMinutosAntes { get; set; }

    public IReadOnlyCollection<int>? CategoriaIds { get; set; } = Array.Empty<int>();

    public IReadOnlyList<ChecklistItemInput>? Checklist { get; set; } = Array.Empty<ChecklistItemInput>();
}
