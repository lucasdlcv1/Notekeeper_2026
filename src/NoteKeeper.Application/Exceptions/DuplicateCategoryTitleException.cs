namespace NoteKeeper.Application.Exceptions;

public sealed class DuplicateCategoryTitleException : Exception
{
    public DuplicateCategoryTitleException(Exception? innerException = null)
        : base("Já existe uma categoria com esse título.", innerException)
    {
    }
}
