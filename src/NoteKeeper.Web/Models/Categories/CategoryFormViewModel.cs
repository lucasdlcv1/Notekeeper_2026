using System.ComponentModel.DataAnnotations;

namespace NoteKeeper.Web.Models.Categories;

public sealed class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "O título da categoria é obrigatório.")]
    [StringLength(60, ErrorMessage = "O título da categoria deve ter no máximo 60 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;
}
