using System.ComponentModel.DataAnnotations;

namespace NoteKeeper.Web.Models.Notes;

public sealed class ChecklistItemFormViewModel
{
    public int Id { get; set; }

    [StringLength(200, ErrorMessage = "Cada item do checklist deve ter no máximo 200 caracteres.")]
    [Display(Name = "Item")]
    public string? Texto { get; set; }

    [Display(Name = "Concluído")]
    public bool Concluido { get; set; }
}
