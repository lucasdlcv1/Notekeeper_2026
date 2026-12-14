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
    }
}
