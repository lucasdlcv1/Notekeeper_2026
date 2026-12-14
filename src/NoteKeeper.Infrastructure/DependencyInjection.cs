using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Application.Abstractions;
using NoteKeeper.Infrastructure.Persistence;
using NoteKeeper.Infrastructure.Repositories;

namespace NoteKeeper.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "A connection string 'DefaultConnection' não foi configurada. " +
                "Defina-a em appsettings.json ou em user secrets.");
        }

        services.AddDbContext<NoteKeeperDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();

        return services;
    }
}