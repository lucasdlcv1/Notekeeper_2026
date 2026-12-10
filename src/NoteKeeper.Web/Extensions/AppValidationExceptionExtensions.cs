using Microsoft.AspNetCore.Mvc.ModelBinding;
using NoteKeeper.Application.Exceptions;

namespace NoteKeeper.Web.Extensions;

public static class AppValidationExceptionExtensions
{
    public static void AddToModelState(
        this AppValidationException exception,
        ModelStateDictionary modelState)
    {
        foreach (KeyValuePair<string, string[]> error in exception.Errors)
        {
            foreach (string message in error.Value)
            {
                modelState.AddModelError(error.Key, message);
            }
        }
    }
}
