namespace NoteKeeper.Web.Models.Notes;

public sealed class NotesIndexViewModel
{
    public IReadOnlyList<NoteListItemViewModel> Notas { get; init; } =
        Array.Empty<NoteListItemViewModel>();

    public IReadOnlyList<CategoryOptionViewModel> Categorias { get; init; } =
        Array.Empty<CategoryOptionViewModel>();

    public IReadOnlySet<int> CategoriasSelecionadas { get; init; } =
        new HashSet<int>();

    public DateOnly? DataInicio { get; init; }

    public DateOnly? DataFim { get; init; }

    public bool TemFiltro =>
        CategoriasSelecionadas.Count > 0 || TemFiltroData;

    public bool TemFiltroData => DataInicio.HasValue || DataFim.HasValue;

    public bool TemCategorias => Categorias.Count > 0;

    public bool TemNotas => Notas.Count > 0;
}
