namespace NoteKeeper.Domain.Entities;

public sealed class Category
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; }

    public DateTime AtualizadoEm { get; set; }

    public ICollection<Note> Notas { get; set; } = new List<Note>();
}