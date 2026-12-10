namespace NoteKeeper.Web.Models.Categories;

public sealed record CategoryListItemViewModel(
    int Id,
    string Titulo,
    DateTime CriadoEm,
    DateTime AtualizadoEm);
