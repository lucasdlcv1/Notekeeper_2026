using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Domain.Entities;
using NoteKeeper.Infrastructure.Persistence.Entities;

namespace NoteKeeper.Infrastructure.Persistence.Configurations;

public sealed class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("Notes");
        builder.HasKey(note => note.Id);

        builder.Property(note => note.Titulo)
            .HasMaxLength(120)
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(note => note.Descricao)
            .HasMaxLength(4000)
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(note => note.Prioridade)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(note => note.DataEvento)
            .HasColumnType("date");

        builder.Property(note => note.HoraEvento)
            .HasColumnType("time(0)");

        builder.Property(note => note.AvisoMinutosAntes);

        builder.Property(note => note.CriadoEm)
            .IsRequired();

        builder.Property(note => note.AtualizadoEm)
            .IsRequired();

        builder.Property(note => note.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(note => new { note.IsDeleted, note.CriadoEm })
            .HasDatabaseName("IX_Notes_IsDeleted_CriadoEm")
            .IsDescending(false, true);

        builder.HasIndex(note => new { note.IsDeleted, note.DataEvento })
            .HasDatabaseName("IX_Notes_IsDeleted_DataEvento");

        builder.HasQueryFilter(note => !note.IsDeleted);

        builder.HasMany(note => note.Checklist)
            .WithOne(item => item.Note)
            .HasForeignKey(item => item.NoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(note => note.Categorias)
            .WithMany(category => category.Notas)
            .UsingEntity<NoteCategory>(
                join => join
                    .HasOne(noteCategory => noteCategory.Category)
                    .WithMany()
                    .HasForeignKey(noteCategory => noteCategory.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade),
                join => join
                    .HasOne(noteCategory => noteCategory.Note)
                    .WithMany()
                    .HasForeignKey(noteCategory => noteCategory.NoteId)
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("NoteCategories");
                    join.HasKey(noteCategory => new
                    {
                        noteCategory.NoteId,
                        noteCategory.CategoryId
                    });
                    join.HasIndex(noteCategory => noteCategory.CategoryId)
                        .HasDatabaseName("IX_NoteCategories_CategoryId");
                    join.HasQueryFilter(noteCategory => !noteCategory.Note.IsDeleted);
                });
    }
}