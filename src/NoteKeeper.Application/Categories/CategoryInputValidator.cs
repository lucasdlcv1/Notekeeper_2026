using FluentValidation;

namespace NoteKeeper.Application.Categories;

public sealed class CategoryInputValidator : AbstractValidator<CategoryInput>
{
    public CategoryInputValidator()
    {
        RuleFor(input => input.Titulo)
            .NotEmpty()
            .WithMessage("O título da categoria é obrigatório.")
            .MaximumLength(60)
            .WithMessage("O título da categoria deve ter no máximo 60 caracteres.");
    }
}