using NoteKeeper.Application.Categories;
using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Application.Notes;

public sealed record NoteDto(
    int Id,
    string? Titulo,
    string? Descricao,
    NotePriority Prioridade,
    DateTime CriadoEm,
    DateTime AtualizadoEm,
    IReadOnlyList<CategoryDto> Categorias,
    IReadOnlyList<ChecklistItemDto> Checklist,
    DateOnly? DataEvento,
    TimeOnly? HoraEvento,
    int? AvisoMinutosAntes);
