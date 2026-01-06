

using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistance.Configurations;

public class BookConfig : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books", "dbo");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
               .ValueGeneratedOnAdd();

        builder.Property(p => p.Name)
               .IsUnicode()
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Author)
               .IsUnicode()
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Publisher)
               .IsUnicode()
               .HasMaxLength(100);

        builder.Property(p => p.Genre)
               .IsUnicode()
               .HasMaxLength(50);

        builder.Property(p => p.PublicationDate)
               .IsRequired();

        builder.Property(p => p.IsAvailable);

        builder.HasIndex(d => new { d.Name, d.Author, d.Publisher })
               .IsUnique();
    }
}
