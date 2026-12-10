namespace NoteKeeper.Application.Categories;

public sealed record CategoryDto(
    int Id,
    string Titulo,
    DateTime CriadoEm,
    DateTime AtualizadoEm);