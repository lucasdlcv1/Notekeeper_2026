using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Domain.Entities;

namespace NoteKeeper.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Titulo)
            .HasMaxLength(60)
            .IsRequired()
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(category => category.CriadoEm)
            .IsRequired();

        builder.Property(category => category.AtualizadoEm)
            .IsRequired();

        builder.HasIndex(category => category.Titulo)
            .IsUnique()
            .HasDatabaseName("IX_Categories_Titulo");
    }
}