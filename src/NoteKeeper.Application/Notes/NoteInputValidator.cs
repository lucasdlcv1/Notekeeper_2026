using FluentValidation;

namespace NoteKeeper.Application.Notes;

public sealed class NoteInputValidator : AbstractValidator<NoteInput>
{
    public NoteInputValidator()
    {
        RuleFor(input => input.Titulo)
            .MaximumLength(120)
            .WithMessage("O título da nota deve ter no máximo 120 caracteres.");

        RuleFor(input => input.Descricao)
            .MaximumLength(4000)
            .WithMessage("A descrição da nota deve ter no máximo 4.000 caracteres.");

        RuleFor(input => input.Prioridade)
            .IsInEnum()
            .WithMessage("A prioridade da nota é inválida.");

        RuleFor(input => input.Checklist)
            .Must(checklist => checklist is null || checklist.Count <= 50)
            .WithMessage("Uma nota pode ter no máximo 50 itens de checklist.");

        RuleForEach(input => input.Checklist)
            .ChildRules(item =>
            {
                item.RuleFor(checklistItem => checklistItem.Texto)
                    .MaximumLength(200)
                    .WithMessage("Cada item do checklist deve ter no máximo 200 caracteres.");
            });
    }
}
