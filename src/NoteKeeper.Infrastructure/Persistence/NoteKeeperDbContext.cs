using Microsoft.EntityFrameworkCore;
using NoteKeeper.Domain.Entities;
using NoteKeeper.Infrastructure.Persistence.Entities;

namespace NoteKeeper.Infrastructure.Persistence;

public sealed class NoteKeeperDbContext : DbContext
{
    public NoteKeeperDbContext(DbContextOptions<NoteKeeperDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<NoteCategory> NoteCategories => Set<NoteCategory>();

    public DbSet<NoteChecklistItem> NoteChecklistItems => Set<NoteChecklistItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NoteKeeperDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditTimestamps()
    {
        DateTime utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                switch (entry.Entity)
                {
                    case Note note:
                        note.CriadoEm = utcNow;
                        note.AtualizadoEm = utcNow;
                        break;

                    case Category category:
                        category.CriadoEm = utcNow;
                        category.AtualizadoEm = utcNow;
                        break;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                switch (entry.Entity)
                {
                    case Note note:
                        note.AtualizadoEm = utcNow;
                        entry.Property(nameof(Note.CriadoEm)).IsModified = false;
                        break;

                    case Category category:
                        category.AtualizadoEm = utcNow;
                        entry.Property(nameof(Category.CriadoEm)).IsModified = false;
                        break;
                }
            }
        }
    }
}