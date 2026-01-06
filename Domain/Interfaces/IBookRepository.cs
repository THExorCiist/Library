using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Task AddAsync(Book book, CancellationToken cancellationToken = default);

    void Update(Book book);

    void Remove(Book book);

    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IEnumerable<Book>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string name, string author, string publisher, CancellationToken cancellationToken);
}
