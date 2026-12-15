using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Notes;
using NoteKeeper.Web.Models.Calendar;

namespace NoteKeeper.Web.Controllers;

public sealed class CalendarController : Controller
{
    private readonly INoteService _noteService;

    public CalendarController(INoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<IActionResult> Index(
        int? ano,
        int? mes,
        CancellationToken cancellationToken)
    {
        DateOnly hoje = DateOnly.FromDateTime(DateTime.Today);
        int anoAtual = hoje.Year;
        int mesAtual = hoje.Month;

        int anoVisualizado = ano is >= 1 and <= 9999 ? ano.Value : anoAtual;
        int mesVisualizado = mes is >= 1 and <= 12 ? mes.Value : mesAtual;

        var primeiroDia = new DateOnly(anoVisualizado, mesVisualizado, 1);

        int deslocamento = ((int)primeiroDia.DayOfWeek + 6) % 7;
        DateOnly inicioGrade = primeiroDia.AddDays(-deslocamento);
        int totalDias = deslocamento + DateTime.DaysInMonth(anoVisualizado, mesVisualizado);
        int totalCelulas = (int)Math.Ceiling(totalDias / 7d) * 7;
        int ultimoIndiceGrade = Math.Min(
            totalCelulas - 1,
            DateOnly.MaxValue.DayNumber - inicioGrade.DayNumber);
        DateOnly fimGrade = inicioGrade.AddDays(ultimoIndiceGrade);

        IReadOnlyList<NoteDto> notas = await _noteService.GetAllAsync(
            null,
            inicioGrade,
            fimGrade,
            cancellationToken);

        ILookup<DateOnly, NoteDto> notasPorDia = notas
            .Where(nota => nota.DataEvento.HasValue)
            .ToLookup(nota => nota.DataEvento!.Value);

        var dias = new List<CalendarDayViewModel>(totalCelulas);

        for (int indice = 0; indice < totalCelulas; indice++)
        {
            DateOnly data = inicioGrade.AddDays(indice);

            IReadOnlyList<CalendarNoteViewModel> notasDoDia = notasPorDia[data]
                .OrderBy(nota => nota.HoraEvento ?? TimeOnly.MinValue)
                .ThenBy(nota => nota.Titulo ?? string.Empty)
                .Select(nota => new CalendarNoteViewModel(
                    nota.Id,
                    nota.Titulo,
                    nota.HoraEvento,
                    nota.Prioridade))
                .ToList();

            dias.Add(new CalendarDayViewModel(
                data,
                data.Month == mesVisualizado && data.Year == anoVisualizado,
                data == hoje,
                notasDoDia));
        }

        DateOnly mesAnterior =
            anoVisualizado == 1 && mesVisualizado == 1
                ? primeiroDia
                : primeiroDia.AddMonths(-1);
        DateOnly mesSeguinte =
            anoVisualizado == 9999 && mesVisualizado == 12
                ? primeiroDia
                : primeiroDia.AddMonths(1);

        var model = new CalendarViewModel
        {
            Ano = anoVisualizado,
            Mes = mesVisualizado,
            AnoAnterior = mesAnterior.Year,
            MesAnterior = mesAnterior.Month,
            AnoProximo = mesSeguinte.Year,
            MesProximo = mesSeguinte.Month,
            EhMesAtual =
                anoVisualizado == anoAtual && mesVisualizado == mesAtual,
            Dias = dias
        };

        ViewData["MesAtual"] = Capitalize(
            primeiroDia.ToString("MMMM 'de' yyyy", new CultureInfo("pt-BR")));

        return View(model);
    }

    private static string Capitalize(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToUpper(value[0], new CultureInfo("pt-BR")) + value[1..];
    }
}
