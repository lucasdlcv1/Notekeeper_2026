namespace NoteKeeper.Domain.Entities;

public sealed class NoteChecklistItem
{
    public int Id { get; set; }

    public int NoteId { get; set; }

    public Note Note { get; set; } = null!;

    public string Texto { get; set; } = string.Empty;

    public bool Concluido { get; set; }

    public int Ordem { get; set; }
}
