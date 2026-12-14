using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Application.Categories;
using NoteKeeper.Application.Notes;

namespace NoteKeeper.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IValidator<CategoryInput>, CategoryInputValidator>();
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<IValidator<NoteInput>, NoteInputValidator>();

        return services;
    }
}
