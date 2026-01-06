using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistance.Configurations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Context;

public class LibraryContext:DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
      : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryContext).Assembly);
    }
    public virtual DbSet<Member> Members { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<Borrow> Borrows { get; set; }
}
