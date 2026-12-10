using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Application.Categories;

namespace NoteKeeper.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IValidator<CategoryInput>, CategoryInputValidator>();

        return services;
    }
}
