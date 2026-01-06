using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Configurations;

public class BorrowConfig : IEntityTypeConfiguration<Borrow>
{
    public void Configure(EntityTypeBuilder<Borrow> builder)
    {
        builder.ToTable("Borrows", "dbo");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .ValueGeneratedOnAdd();

        builder.Property(b => b.BorrowDate)
               .IsRequired();

        builder.Property(b => b.DueDate)
               .IsRequired();

        builder.Property(b => b.ReturnDate)
               .IsRequired(false);

        builder.Property(b => b.DaysLate)
               .HasDefaultValue(0);

        builder.HasIndex(b => new { b.MemberId, b.BookId, b.BorrowDate })
               .IsUnique();

        builder.HasOne(br => br.Member)
                .WithMany(m => m.Borrows)
                .HasForeignKey(br => br.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(br => br.Book)
               .WithMany(b => b.Borrows)
               .HasForeignKey(br => br.BookId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(br => new { br.MemberId, br.BookId, br.BorrowDate })
               .IsUnique();

    }
}

