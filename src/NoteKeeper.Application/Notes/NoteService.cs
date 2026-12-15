using FluentValidation;
using NoteKeeper.Application.Abstractions;
using NoteKeeper.Application.Categories;
using NoteKeeper.Application.Exceptions;
using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Application.Notes;

public sealed class NoteService : INoteService
{
    private const string MissingCategoriesMessage =
        "Uma ou mais categorias selecionadas não existem.";

    private readonly INoteRepository _noteRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IValidator<NoteInput> _validator;

    public NoteService(
        INoteRepository noteRepository,
        ICategoryRepository categoryRepository,
        IValidator<NoteInput> validator)
    {
        _noteRepository = noteRepository;
        _categoryRepository = categoryRepository;
        _validator = validator;
    }

    public async Task<IReadOnlyList<NoteDto>> GetAllAsync(
        IReadOnlyCollection<int>? categoriaIds = null,
        DateOnly? dataInicio = null,
        DateOnly? dataFim = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Note> notes = await _noteRepository.GetAllAsync(
            NormalizeCategoryIds(categoriaIds),
            dataInicio,
            dataFim,
            cancellationToken);

        return notes.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<NoteDto>> GetWithReminderAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Note> notes =
            await _noteRepository.GetWithReminderAsync(cancellationToken);

        return notes.Select(ToDto).ToList();
    }

    public async Task<NoteDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        Note? note = await _noteRepository.GetByIdAsync(id, cancellationToken);

        return note is null ? null : ToDto(note);
    }

    public async Task<int> CreateAsync(
        NoteInput input,
        CancellationToken cancellationToken = default)
    {
        NoteInput normalized = await ValidateAndNormalizeAsync(input, cancellationToken);
        IReadOnlyList<Category> categorias = await GetCategoriesAsync(
            normalized.CategoriaIds ?? Array.Empty<int>(),
            cancellationToken);

        var note = new Note
        {
            Titulo = normalized.Titulo,
            Descricao = normalized.Descricao,
            Prioridade = normalized.Prioridade,
            DataEvento = normalized.DataEvento,
            HoraEvento = normalized.HoraEvento,
            AvisoMinutosAntes = normalized.AvisoMinutosAntes,
            Categorias = categorias.ToList(),
            Checklist = MapNewChecklist(normalized.Checklist)
        };

        await _noteRepository.AddAsync(note, cancellationToken);

        return note.Id;
    }

    public async Task<bool> UpdateAsync(
        int id,
        NoteInput input,
        CancellationToken cancellationToken = default)
    {
        Note? note = await _noteRepository.GetByIdAsync(id, cancellationToken);

        if (note is null)
        {
            return false;
        }

        NoteInput normalized = await ValidateAndNormalizeAsync(input, cancellationToken);
        IReadOnlyList<Category> categorias = await GetCategoriesAsync(
            normalized.CategoriaIds ?? Array.Empty<int>(),
            cancellationToken);

        note.Titulo = normalized.Titulo;
        note.Descricao = normalized.Descricao;
        note.Prioridade = normalized.Prioridade;
        note.DataEvento = normalized.DataEvento;
        note.HoraEvento = normalized.HoraEvento;
        note.AvisoMinutosAntes = normalized.AvisoMinutosAntes;
        note.AtualizadoEm = DateTime.UtcNow;

        note.Categorias.Clear();

        foreach (Category categoria in categorias)
        {
            note.Categorias.Add(categoria);
        }

        SyncChecklist(note, normalized.Checklist);

        await _noteRepository.UpdateAsync(note, cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        Note? note = await _noteRepository.GetByIdAsync(id, cancellationToken);

        if (note is null)
        {
            return false;
        }

        await _noteRepository.DeleteAsync(note, cancellationToken);

        return true;
    }

    public async Task<bool> SetChecklistItemCompletedAsync(
        int noteId,
        int itemId,
        bool concluido,
        CancellationToken cancellationToken = default)
    {
        Note? note = await _noteRepository.GetByIdAsync(noteId, cancellationToken);

        if (note is null)
        {
            return false;
        }

        NoteChecklistItem? item = note.Checklist
            .FirstOrDefault(checklistItem => checklistItem.Id == itemId);

        if (item is null)
        {
            return false;
        }

        if (item.Concluido != concluido)
        {
            item.Concluido = concluido;
            note.AtualizadoEm = DateTime.UtcNow;
            await _noteRepository.UpdateAsync(note, cancellationToken);
        }

        return true;
    }

    private async Task<NoteInput> ValidateAndNormalizeAsync(
        NoteInput input,
        CancellationToken cancellationToken)
    {
        var normalized = new NoteInput
        {
            Titulo = NormalizeText(input.Titulo),
            Descricao = NormalizeText(input.Descricao),
            Prioridade = input.Prioridade,
            DataEvento = input.DataEvento,
            HoraEvento = input.HoraEvento,
            AvisoMinutosAntes = input.AvisoMinutosAntes,
            CategoriaIds = NormalizeCategoryIds(input.CategoriaIds),
            Checklist = NormalizeChecklist(input.Checklist)
        };

        var validationResult = await _validator.ValidateAsync(normalized, cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }

        if (!normalized.DataEvento.HasValue)
        {
            normalized.HoraEvento = null;
            normalized.AvisoMinutosAntes = null;
        }

        return normalized;
    }

    private async Task<IReadOnlyList<Category>> GetCategoriesAsync(
        IReadOnlyCollection<int> categoriaIds,
        CancellationToken cancellationToken)
    {
        if (categoriaIds.Count == 0)
        {
            return Array.Empty<Category>();
        }

        IReadOnlyList<Category> categorias = await _categoryRepository.GetByIdsAsync(
            categoriaIds,
            cancellationToken);

        if (categorias.Count != categoriaIds.Count)
        {
            throw new AppValidationException(string.Empty, MissingCategoriesMessage);
        }

        return categorias;
    }

    private static string? NormalizeText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }

    private static IReadOnlyList<int> NormalizeCategoryIds(
        IReadOnlyCollection<int>? categoriaIds)
    {
        if (categoriaIds is null || categoriaIds.Count == 0)
        {
            return Array.Empty<int>();
        }

        return categoriaIds.Distinct().ToArray();
    }

    private static IReadOnlyList<ChecklistItemInput> NormalizeChecklist(
        IReadOnlyList<ChecklistItemInput>? checklist)
    {
        if (checklist is null || checklist.Count == 0)
        {
            return Array.Empty<ChecklistItemInput>();
        }

        var normalized = new List<ChecklistItemInput>();

        foreach (ChecklistItemInput? item in checklist)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Texto))
            {
                continue;
            }

            normalized.Add(new ChecklistItemInput
            {
                Id = item.Id,
                Texto = item.Texto.Trim(),
                Concluido = item.Concluido
            });
        }

        return normalized;
    }

    private static List<NoteChecklistItem> MapNewChecklist(
        IReadOnlyList<ChecklistItemInput>? checklist) =>
        (checklist ?? Array.Empty<ChecklistItemInput>())
            .Select((item, index) => new NoteChecklistItem
            {
                Texto = item.Texto!,
                Concluido = item.Concluido,
                Ordem = index
            })
            .ToList();

    private static void SyncChecklist(
        Note note,
        IReadOnlyList<ChecklistItemInput>? checklist)
    {
        IReadOnlyList<ChecklistItemInput> desired =
            checklist ?? Array.Empty<ChecklistItemInput>();
        Dictionary<int, NoteChecklistItem> existingById = note.Checklist
            .ToDictionary(item => item.Id);
        var keptIds = new HashSet<int>();

        for (int index = 0; index < desired.Count; index++)
        {
            ChecklistItemInput inputItem = desired[index];

            if (inputItem.Id > 0 &&
                existingById.TryGetValue(inputItem.Id, out NoteChecklistItem? existing) &&
                keptIds.Add(inputItem.Id))
            {
                existing.Texto = inputItem.Texto!;
                existing.Concluido = inputItem.Concluido;
                existing.Ordem = index;
            }
            else
            {
                note.Checklist.Add(new NoteChecklistItem
                {
                    Texto = inputItem.Texto!,
                    Concluido = inputItem.Concluido,
                    Ordem = index
                });
            }
        }

        foreach (NoteChecklistItem removed in note.Checklist
                     .Where(item => item.Id != 0 && !keptIds.Contains(item.Id))
                     .ToList())
        {
            note.Checklist.Remove(removed);
        }
    }

    private static NoteDto ToDto(Note note) =>
        new(
            note.Id,
            note.Titulo,
            note.Descricao,
            note.Prioridade,
            note.CriadoEm,
            note.AtualizadoEm,
            note.Categorias
                .OrderBy(categoria => categoria.Titulo)
                .Select(categoria => new CategoryDto(
                    categoria.Id,
                    categoria.Titulo,
                    categoria.CriadoEm,
                    categoria.AtualizadoEm))
                .ToList(),
            note.Checklist
                .OrderBy(item => item.Ordem)
                .ThenBy(item => item.Id)
                .Select(item => new ChecklistItemDto(
                    item.Id,
                    item.Texto,
                    item.Concluido,
                    item.Ordem))
                .ToList(),
            note.DataEvento,
            note.HoraEvento,
            note.AvisoMinutosAntes);
}
