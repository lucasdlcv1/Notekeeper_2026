using Microsoft.EntityFrameworkCore;
using NoteKeeper.Infrastructure.Persistence.Seed;

namespace NoteKeeper.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDevelopmentAsync(
        NoteKeeperDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        await NoteKeeperSeeder.SeedAsync(dbContext, cancellationToken);
    }
}
