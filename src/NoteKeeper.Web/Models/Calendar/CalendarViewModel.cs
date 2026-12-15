using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Web.Models.Calendar;

public sealed class CalendarViewModel
{
    public int Ano { get; init; }

    public int Mes { get; init; }

    public int AnoAnterior { get; init; }

    public int MesAnterior { get; init; }

    public int AnoProximo { get; init; }

    public int MesProximo { get; init; }

    public bool EhMesAtual { get; init; }

    public IReadOnlyList<CalendarDayViewModel> Dias { get; init; } =
        Array.Empty<CalendarDayViewModel>();
}

public sealed record CalendarDayViewModel(
    DateOnly Data,
    bool DoMes,
    bool EhHoje,
    IReadOnlyList<CalendarNoteViewModel> Notas);

public sealed record CalendarNoteViewModel(
    int Id,
    string? Titulo,
    TimeOnly? HoraEvento,
    NotePriority Prioridade)
{
    public string HoraFormatada => HoraEvento.HasValue
        ? HoraEvento.Value.ToString("HH:mm")
        : "Dia inteiro";
}
