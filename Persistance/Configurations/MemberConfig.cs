using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Configurations;

public class MemberConfig : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members", "dbo");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
               .ValueGeneratedOnAdd();

        builder.Property(m => m.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.LastName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.EmailAddress)
               .HasMaxLength(200);

        builder.Property(m => m.PhoneNumber)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(m => m.DateOfBirth)
               .IsRequired();

        builder.Property(m => m.RegisterationDate);
    }
}
