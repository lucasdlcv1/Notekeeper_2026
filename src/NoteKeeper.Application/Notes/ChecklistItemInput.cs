namespace NoteKeeper.Application.Notes;

public sealed class ChecklistItemInput
{
    public int Id { get; set; }

    public string? Texto { get; set; }

    public bool Concluido { get; set; }
}
