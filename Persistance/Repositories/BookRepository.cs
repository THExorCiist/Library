using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ILogger<BookRepository> _logger;
    private readonly LibraryContext _context;
    public BookRepository(LibraryContext context, ILogger<BookRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
         await _context.Books.AddAsync(book,cancellationToken);
    }

    public async Task<bool> ExistsAsync(string name, string author, string publisher, CancellationToken cancellationToken)
    {
       return await _context.Books.AnyAsync(
            b => b.Name == name && b.Author == author && b.Publisher == publisher, cancellationToken);
    }

    public async Task<IEnumerable<Book>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Books.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
       return await _context.Books.FirstOrDefaultAsync(b => b.Id == id,cancellationToken);
    }

    public void Remove(Book book)
    {
        _context.Books.Remove(book);
    }

    public void Update(Book book)
    {
        _context.Books.Update(book);
    }
}


