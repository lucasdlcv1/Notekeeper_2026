using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Application.Abstractions;
using NoteKeeper.Application.Exceptions;
using NoteKeeper.Domain.Entities;
using NoteKeeper.Infrastructure.Persistence;

namespace NoteKeeper.Infrastructure.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly NoteKeeperDbContext _dbContext;

    public CategoryRepository(NoteKeeperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Titulo)
            .ToListAsync(cancellationToken);
    }

    public Task<Category?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories
            .SingleOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<Category>();
        }

        return await _dbContext.Categories
            .Where(category => ids.Contains(category.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> TituloExistsAsync(
        string titulo,
        int? ignoreId = null,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AnyAsync(
            category => category.Titulo == titulo
                && (ignoreId == null || category.Id != ignoreId),
            cancellationToken);
    }

    public async Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Categories.Add(category);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueTitleViolation(exception))
        {
            throw new DuplicateCategoryTitleException(exception);
        }
    }

    public async Task UpdateAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueTitleViolation(exception))
        {
            throw new DuplicateCategoryTitleException(exception);
        }
    }

    public async Task DeleteAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static bool IsUniqueTitleViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 2601 or 2627 };
    }
}
