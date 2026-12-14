namespace NoteKeeper.Web.Models.Notes;

public sealed class NotesIndexViewModel
{
    public IReadOnlyList<NoteListItemViewModel> Notas { get; init; } =
        Array.Empty<NoteListItemViewModel>();

    public IReadOnlyList<CategoryOptionViewModel> Categorias { get; init; } =
        Array.Empty<CategoryOptionViewModel>();

    public IReadOnlySet<int> CategoriasSelecionadas { get; init; } =
        new HashSet<int>();

    public bool TemFiltro => CategoriasSelecionadas.Count > 0;

    public bool TemCategorias => Categorias.Count > 0;

    public bool TemNotas => Notas.Count > 0;
}
