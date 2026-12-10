namespace NoteKeeper.Application.Exceptions;

public sealed class AppValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public AppValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("Ocorreram erros de validação.")
    {
        Errors = errors;
    }

    public AppValidationException(string propertyName, string message)
        : this(new Dictionary<string, string[]>
        {
            [propertyName] = new[] { message }
        })
    {
    }
}