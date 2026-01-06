using Application.Interfaces;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryContext _context;

    public UnitOfWork(LibraryContext context)
    {
       _context = context;
    }
    public async Task SaveChangeAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

}
