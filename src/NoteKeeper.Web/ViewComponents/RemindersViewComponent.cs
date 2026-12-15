using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Notes;
using NoteKeeper.Web.Models.Reminders;

namespace NoteKeeper.Web.ViewComponents;

public sealed class RemindersViewComponent : ViewComponent
{
    private readonly INoteService _noteService;

    public RemindersViewComponent(INoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        IReadOnlyList<NoteDto> notes = await _noteService.GetWithReminderAsync();

        IReadOnlyList<ReminderViewModel> reminders = notes
            .Where(note =>
                note.DataEvento.HasValue &&
                note.AvisoMinutosAntes.HasValue)
            .Select(note =>
            {
                string data = note.DataEvento!.Value.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);
                string? hora = note.HoraEvento?.ToString(
                    "HH:mm",
                    CultureInfo.InvariantCulture);
                string editUrl = Url.Action("Edit", "Notes", new { id = note.Id })
                    ?? $"/Notes/Edit/{note.Id}";
                string dayUrl = Url.Action("Index", "Notes", new
                {
                    dataInicio = data,
                    dataFim = data
                }) ?? $"/Notes?dataInicio={data}&dataFim={data}";

                return new ReminderViewModel(
                    note.Id,
                    note.Titulo,
                    data,
                    hora,
                    note.AvisoMinutosAntes!.Value,
                    editUrl,
                    dayUrl);
            })
            .ToList();

        return View(reminders);
    }
}
