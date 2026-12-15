using System.ComponentModel.DataAnnotations;
using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Web.Models.Notes;

public sealed class NoteFormViewModel
{
    public int? Id { get; set; }

    [StringLength(120, ErrorMessage = "O título da nota deve ter no máximo 120 caracteres.")]
    [Display(Name = "Título")]
    public string? Titulo { get; set; }

    [StringLength(4000, ErrorMessage = "A descrição da nota deve ter no máximo 4.000 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [EnumDataType(typeof(NotePriority), ErrorMessage = "A prioridade da nota é inválida.")]
    [Display(Name = "Prioridade")]
    public NotePriority Prioridade { get; set; } = NotePriority.Media;

    [Display(Name = "Data do evento")]
    [DataType(DataType.Date)]
    public DateOnly? DataEvento { get; set; }

    [Display(Name = "Horário do evento")]
    [DataType(DataType.Time)]
    public TimeOnly? HoraEvento { get; set; }

    [Display(Name = "Notificação")]
    public int? AvisoMinutosAntes { get; set; }

    [Display(Name = "Categorias")]
    public List<int> CategoriaIds { get; set; } = new();

    [Display(Name = "Usar checklist")]
    public bool UsarChecklist { get; set; }

    public List<ChecklistItemFormViewModel> Checklist { get; set; } = new();

    public IReadOnlyList<CategoryOptionViewModel> CategoriasDisponiveis { get; set; } =
        Array.Empty<CategoryOptionViewModel>();
}
