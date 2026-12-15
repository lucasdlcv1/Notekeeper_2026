using Microsoft.EntityFrameworkCore;
using NoteKeeper.Application.Abstractions;
using NoteKeeper.Domain.Entities;
using NoteKeeper.Infrastructure.Persistence;

namespace NoteKeeper.Infrastructure.Repositories;

public sealed class NoteRepository : INoteRepository
{
    private readonly NoteKeeperDbContext _dbContext;

    public NoteRepository(NoteKeeperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Note>> GetAllAsync(
        IReadOnlyCollection<int>? categoriaIds = null,
        DateOnly? dataInicio = null,
        DateOnly? dataFim = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Note> query = _dbContext.Notes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(note => note.Categorias)
            .Include(note => note.Checklist.OrderBy(item => item.Ordem));

        if (categoriaIds is not null && categoriaIds.Count > 0)
        {
            IReadOnlyCollection<int> ids = categoriaIds;

            query = query.Where(note =>
                note.Categorias.Any(categoria => ids.Contains(categoria.Id)));
        }

        if (dataInicio.HasValue)
        {
            DateOnly inicio = dataInicio.Value;
            query = query.Where(note =>
                note.DataEvento.HasValue && note.DataEvento.Value >= inicio);
        }

        if (dataFim.HasValue)
        {
            DateOnly fim = dataFim.Value;
            query = query.Where(note =>
                note.DataEvento.HasValue && note.DataEvento.Value <= fim);
        }

        return await query
            .OrderByDescending(note => note.CriadoEm)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Note>> GetWithReminderAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Notes
            .AsNoTracking()
            .Where(note =>
                note.DataEvento.HasValue &&
                note.AvisoMinutosAntes.HasValue)
            .OrderBy(note => note.DataEvento)
            .ThenBy(note => note.HoraEvento)
            .ThenBy(note => note.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Note?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Notes
            .AsSplitQuery()
            .Include(note => note.Categorias)
            .Include(note => note.Checklist.OrderBy(item => item.Ordem))
            .SingleOrDefaultAsync(note => note.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        Note note,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Notes.Add(note);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Note note,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Note note,
        CancellationToken cancellationToken = default)
    {
        note.IsDeleted = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
