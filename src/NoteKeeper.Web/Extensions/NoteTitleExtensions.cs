namespace NoteKeeper.Web.Extensions;

public static class NoteTitleExtensions
{
    public static string ToDisplayTitle(this string? titulo) =>
        string.IsNullOrWhiteSpace(titulo) ? "(Sem título)" : titulo.Trim();
}
