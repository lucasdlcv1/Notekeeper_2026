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

        RuleFor(input => input.HoraEvento)
            .Null()
            .When(input => !input.DataEvento.HasValue)
            .WithMessage("Informe uma data de evento para definir o horário.");

        RuleFor(input => input.AvisoMinutosAntes)
            .Null()
            .When(input => !input.DataEvento.HasValue)
            .WithMessage("Informe uma data de evento para configurar a notificação.");

        RuleFor(input => input.AvisoMinutosAntes)
            .Must(minutos => minutos is null or 5 or 15 or 30 or 60 or 1440)
            .When(input => input.DataEvento.HasValue)
            .WithMessage("A antecedência de notificação é inválida.");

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
