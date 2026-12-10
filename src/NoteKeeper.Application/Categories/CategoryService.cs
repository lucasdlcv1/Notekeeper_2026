using FluentValidation;
using NoteKeeper.Application.Abstractions;
using NoteKeeper.Application.Exceptions;
using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Application.Categories;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IValidator<CategoryInput> _validator;

    public CategoryService(
        ICategoryRepository repository,
        IValidator<CategoryInput> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> categories = await _repository.GetAllAsync(cancellationToken);

        return categories.Select(ToDto).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        Category? category = await _repository.GetByIdAsync(id, cancellationToken);

        return category is null ? null : ToDto(category);
    }

    public async Task<int> CreateAsync(
        CategoryInput input,
        CancellationToken cancellationToken = default)
    {
        CategoryInput normalized = await ValidateAndNormalizeAsync(
            input,
            ignoreId: null,
            cancellationToken);

        var category = new Category
        {
            Titulo = normalized.Titulo
        };

        try
        {
            await _repository.AddAsync(category, cancellationToken);
        }
        catch (DuplicateCategoryTitleException)
        {
            throw CreateDuplicateTitleException();
        }

        return category.Id;
    }

    public async Task<bool> UpdateAsync(
        int id,
        CategoryInput input,
        CancellationToken cancellationToken = default)
    {
        Category? category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        CategoryInput normalized = await ValidateAndNormalizeAsync(
            input,
            ignoreId: id,
            cancellationToken);

        category.Titulo = normalized.Titulo;

        try
        {
            await _repository.UpdateAsync(category, cancellationToken);
        }
        catch (DuplicateCategoryTitleException)
        {
            throw CreateDuplicateTitleException();
        }

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        Category? category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        await _repository.DeleteAsync(category, cancellationToken);

        return true;
    }

    private async Task<CategoryInput> ValidateAndNormalizeAsync(
        CategoryInput input,
        int? ignoreId,
        CancellationToken cancellationToken)
    {
        var normalized = new CategoryInput
        {
            Titulo = input.Titulo?.Trim() ?? string.Empty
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

        bool tituloJaExiste = await _repository.TituloExistsAsync(
            normalized.Titulo,
            ignoreId,
            cancellationToken);

        if (tituloJaExiste)
        {
            throw new AppValidationException(
                nameof(CategoryInput.Titulo),
                "Já existe uma categoria com esse título.");
        }

        return normalized;
    }

    private static CategoryDto ToDto(Category category) =>
        new(
            category.Id,
            category.Titulo,
            category.CriadoEm,
            category.AtualizadoEm);

    private static AppValidationException CreateDuplicateTitleException() =>
        new(
            nameof(CategoryInput.Titulo),
            "Já existe uma categoria com esse título.");
}