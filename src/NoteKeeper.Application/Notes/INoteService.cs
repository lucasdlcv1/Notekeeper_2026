namespace NoteKeeper.Application.Notes;

public interface INoteService
{
    Task<IReadOnlyList<NoteDto>> GetAllAsync(
        IReadOnlyCollection<int>? categoriaIds = null,
        DateOnly? dataInicio = null,
        DateOnly? dataFim = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NoteDto>> GetWithReminderAsync(
        CancellationToken cancellationToken = default);

    Task<NoteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(NoteInput input, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, NoteInput input, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> SetChecklistItemCompletedAsync(
        int noteId,
        int itemId,
        bool concluido,
        CancellationToken cancellationToken = default);
}
