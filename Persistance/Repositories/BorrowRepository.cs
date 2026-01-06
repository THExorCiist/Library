using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly LibraryContext _context;
    private readonly ILogger<BorrowRepository> _logger;
    public BorrowRepository(LibraryContext context, ILogger<BorrowRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(Borrow borrow, CancellationToken cancellationToken = default)
    {
        await _context.Borrows.AddAsync(borrow);
    }

    public void Remove(Borrow borrow)
    {
        _context.Borrows.Remove(borrow);
    }

    public async Task<IEnumerable<Borrow>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Borrows.AsNoTracking().ToListAsync();
    }

    public async Task<Borrow?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Borrows.FirstOrDefaultAsync(b => b.Id == id);
    }

    public void Update(Borrow borrow)
    {
        _context.Borrows.Update(borrow);
    }
}
