using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Domain.Entities;

public sealed class Note
{
    public int Id { get; set; }

    public string? Titulo { get; set; }

    public string? Descricao { get; set; }

    public NotePriority Prioridade { get; set; } = NotePriority.Media;

    public DateOnly? DataEvento { get; set; }

    public TimeOnly? HoraEvento { get; set; }

    public int? AvisoMinutosAntes { get; set; }

    public DateTime CriadoEm { get; set; }

    public DateTime AtualizadoEm { get; set; }

    public bool IsDeleted { get; set; }

    public ICollection<Category> Categorias { get; set; } = new List<Category>();

    public ICollection<NoteChecklistItem> Checklist { get; set; } = new List<NoteChecklistItem>();
}