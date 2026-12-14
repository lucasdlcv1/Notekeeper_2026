using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Infrastructure.Persistence.Configurations;

public sealed class NoteChecklistItemConfiguration : IEntityTypeConfiguration<NoteChecklistItem>
{
    public void Configure(EntityTypeBuilder<NoteChecklistItem> builder)
    {
        builder.ToTable("NoteChecklistItems");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.NoteId)
            .IsRequired();

        builder.Property(item => item.Texto)
            .HasMaxLength(200)
            .IsRequired()
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(item => item.Concluido)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(item => item.Ordem)
            .IsRequired();

        builder.HasIndex(item => new { item.NoteId, item.Ordem })
            .HasDatabaseName("IX_NoteChecklistItems_NoteId_Ordem");

        builder.HasQueryFilter(item => !item.Note.IsDeleted);
    }
}
