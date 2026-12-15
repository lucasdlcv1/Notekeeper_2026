using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Application.Abstractions;

public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetAllAsync(
        IReadOnlyCollection<int>? categoriaIds = null,
        DateOnly? dataInicio = null,
        DateOnly? dataFim = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Note>> GetWithReminderAsync(
        CancellationToken cancellationToken = default);

    Task<Note?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Note note, CancellationToken cancellationToken = default);

    Task UpdateAsync(Note note, CancellationToken cancellationToken = default);

    Task DeleteAsync(Note note, CancellationToken cancellationToken = default);
}
