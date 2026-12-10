using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Categories;
using NoteKeeper.Application.Exceptions;
using NoteKeeper.Web.Extensions;
using NoteKeeper.Web.Models.Categories;

namespace NoteKeeper.Web.Controllers;

public sealed class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryDto> categories =
            await _categoryService.GetAllAsync(cancellationToken);

        var model = categories
            .Select(category => new CategoryListItemViewModel(
                category.Id,
                category.Titulo,
                category.CriadoEm,
                category.AtualizadoEm))
            .ToList();

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _categoryService.CreateAsync(
                new CategoryInput { Titulo = model.Titulo },
                cancellationToken);

            TempData["SuccessMessage"] = "Categoria criada com sucesso.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppValidationException exception)
        {
            exception.AddToModelState(ModelState);

            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        CategoryDto? category = await _categoryService.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return NotFound();
        }

        return View(new CategoryFormViewModel
        {
            Id = category.Id,
            Titulo = category.Titulo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            bool updated = await _categoryService.UpdateAsync(
                id,
                new CategoryInput { Titulo = model.Titulo },
                cancellationToken);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Categoria atualizada com sucesso.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppValidationException exception)
        {
            exception.AddToModelState(ModelState);

            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        CategoryDto? category = await _categoryService.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return NotFound();
        }

        return View(new CategoryDeleteViewModel(category.Id, category.Titulo));
    }

    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await _categoryService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Categoria excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }
}
