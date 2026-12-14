using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Categories;
using NoteKeeper.Application.Exceptions;
using NoteKeeper.Application.Notes;
using NoteKeeper.Web.Extensions;
using NoteKeeper.Web.Models.Notes;

namespace NoteKeeper.Web.Controllers;

public sealed class NotesController : Controller
{
    private readonly INoteService _noteService;
    private readonly ICategoryService _categoryService;

    public NotesController(INoteService noteService, ICategoryService categoryService)
    {
        _noteService = noteService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(
        int[]? categoriaIds,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<int> selectedCategoryIds = categoriaIds?.Distinct().ToArray()
            ?? Array.Empty<int>();

        IReadOnlyList<CategoryDto> categories =
            await _categoryService.GetAllAsync(cancellationToken);

        IReadOnlyList<NoteDto> notes =
            await _noteService.GetAllAsync(selectedCategoryIds, cancellationToken);

        var model = new NotesIndexViewModel
        {
            Notas = notes
                .Select(note => new NoteListItemViewModel(
                    note.Id,
                    note.Titulo,
                    note.Prioridade,
                    note.CriadoEm,
                    note.Categorias
                        .Select(category => new CategoryOptionViewModel(
                            category.Id,
                            category.Titulo))
                        .ToList()))
                .ToList(),
            Categorias = categories
                .Select(category => new CategoryOptionViewModel(
                    category.Id,
                    category.Titulo))
                .ToList(),
            CategoriasSelecionadas = selectedCategoryIds.ToHashSet()
        };

        return View(model);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new NoteFormViewModel
        {
            CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        NoteFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken);

            return View(model);
        }

        try
        {
            await _noteService.CreateAsync(ToInput(model), cancellationToken);

            TempData["SuccessMessage"] = "Nota criada com sucesso.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppValidationException exception)
        {
            exception.AddToModelState(ModelState);
            model.CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken);

            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        NoteDto? note = await _noteService.GetByIdAsync(id, cancellationToken);

        if (note is null)
        {
            return NotFound();
        }

        var model = new NoteFormViewModel
        {
            Id = note.Id,
            Titulo = note.Titulo,
            Descricao = note.Descricao,
            Prioridade = note.Prioridade,
            CategoriaIds = note.Categorias.Select(category => category.Id).ToList(),
            CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        NoteFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken);

            return View(model);
        }

        try
        {
            bool updated = await _noteService.UpdateAsync(
                id,
                ToInput(model),
                cancellationToken);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Nota atualizada com sucesso.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppValidationException exception)
        {
            exception.AddToModelState(ModelState);
            model.CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken);

            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        NoteDto? note = await _noteService.GetByIdAsync(id, cancellationToken);

        if (note is null)
        {
            return NotFound();
        }

        return View(new NoteDeleteViewModel(note.Id, note.Titulo));
    }

    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await _noteService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Nota excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<IReadOnlyList<CategoryOptionViewModel>> GetCategoryOptionsAsync(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryDto> categories =
            await _categoryService.GetAllAsync(cancellationToken);

        return categories
            .Select(category => new CategoryOptionViewModel(category.Id, category.Titulo))
            .ToList();
    }

    private static NoteInput ToInput(NoteFormViewModel model) =>
        new()
        {
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            Prioridade = model.Prioridade,
            CategoriaIds = model.CategoriaIds.Distinct().ToList()
        };
}
