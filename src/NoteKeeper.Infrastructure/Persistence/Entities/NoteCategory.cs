using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Infrastructure.Persistence.Entities;

public sealed class NoteCategory
{
    public int NoteId { get; set; }

    public int CategoryId { get; set; }

    public Note Note { get; set; } = null!;

    public Category Category { get; set; } = null!;
}