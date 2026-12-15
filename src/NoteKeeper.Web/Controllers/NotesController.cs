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
        DateOnly? dataInicio,
        DateOnly? dataFim,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<int> selectedCategoryIds = categoriaIds?.Distinct().ToArray()
            ?? Array.Empty<int>();

        bool periodoInvalido = dataInicio.HasValue &&
            dataFim.HasValue &&
            dataInicio.Value > dataFim.Value;

        if (periodoInvalido)
        {
            ModelState.AddModelError(
                "dataInicio",
                "A data inicial não pode ser posterior à data final.");
        }

        DateOnly? filtroInicio = periodoInvalido ? null : dataInicio;
        DateOnly? filtroFim = periodoInvalido ? null : dataFim;

        IReadOnlyList<CategoryDto> categories =
            await _categoryService.GetAllAsync(cancellationToken);

        IReadOnlyList<NoteDto> notes =
            await _noteService.GetAllAsync(
                selectedCategoryIds,
                filtroInicio,
                filtroFim,
                cancellationToken);

        var model = new NotesIndexViewModel
        {
            Notas = notes
                .Select(note => new NoteListItemViewModel(
                    note.Id,
                    note.Titulo,
                    note.Descricao,
                    note.Prioridade,
                    note.CriadoEm,
                    note.Categorias
                        .Select(category => new CategoryOptionViewModel(
                            category.Id,
                            category.Titulo))
                        .ToList(),
                    note.Checklist
                        .Select(item => new ChecklistItemViewModel(
                            item.Id,
                            item.Texto,
                            item.Concluido))
                        .ToList(),
                    note.DataEvento,
                    note.HoraEvento,
                    note.AvisoMinutosAntes))
                .ToList(),
            Categorias = categories
                .OrderByDescending(category =>
                    selectedCategoryIds.Contains(category.Id))
                .ThenByDescending(category => category.CriadoEm)
                .ThenByDescending(category => category.Id)
                .Select(category => new CategoryOptionViewModel(
                    category.Id,
                    category.Titulo))
                .ToList(),
            CategoriasSelecionadas = selectedCategoryIds.ToHashSet(),
            DataInicio = dataInicio,
            DataFim = dataFim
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
            PrepareFormModel(model);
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
            PrepareFormModel(model);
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
            DataEvento = note.DataEvento,
            HoraEvento = note.HoraEvento,
            AvisoMinutosAntes = note.AvisoMinutosAntes,
            CategoriaIds = note.Categorias.Select(category => category.Id).ToList(),
            UsarChecklist = note.Checklist.Count > 0,
            Checklist = note.Checklist
                .OrderBy(item => item.Ordem)
                .Select(item => new ChecklistItemFormViewModel
                {
                    Id = item.Id,
                    Texto = item.Texto,
                    Concluido = item.Concluido
                })
                .ToList(),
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
            PrepareFormModel(model);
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
            PrepareFormModel(model);
            model.CategoriasDisponiveis = await GetCategoryOptionsAsync(cancellationToken);

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleChecklistItem(
        int noteId,
        int itemId,
        bool concluido,
        int[]? categoriaIds,
        DateOnly? dataInicio,
        DateOnly? dataFim,
        CancellationToken cancellationToken)
    {
        bool updated = await _noteService.SetChecklistItemCompletedAsync(
            noteId,
            itemId,
            concluido,
            cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        int[] selectedCategoryIds = categoriaIds?.Distinct().ToArray()
            ?? Array.Empty<int>();

        return RedirectToAction(nameof(Index), new
        {
            categoriaIds = selectedCategoryIds,
            dataInicio = dataInicio?.ToString("yyyy-MM-dd"),
            dataFim = dataFim?.ToString("yyyy-MM-dd")
        });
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

    private static void PrepareFormModel(NoteFormViewModel model)
    {
        model.Checklist ??= new List<ChecklistItemFormViewModel>();

        if (!model.UsarChecklist)
        {
            model.Checklist.Clear();
        }
    }

    private static NoteInput ToInput(NoteFormViewModel model) =>
        new()
        {
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            Prioridade = model.Prioridade,
            DataEvento = model.DataEvento,
            HoraEvento = model.HoraEvento,
            AvisoMinutosAntes = model.AvisoMinutosAntes,
            CategoriaIds = model.CategoriaIds.Distinct().ToList(),
            Checklist = model.UsarChecklist
                ? model.Checklist
                    .Select(item => new ChecklistItemInput
                    {
                        Id = item.Id,
                        Texto = item.Texto,
                        Concluido = item.Concluido
                    })
                    .ToList()
                : Array.Empty<ChecklistItemInput>()
        };
}
