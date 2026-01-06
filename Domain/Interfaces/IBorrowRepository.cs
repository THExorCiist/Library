using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IBorrowRepository
{
    Task AddAsync(Borrow borrow, CancellationToken cancellationToken = default);
    void Update(Borrow borrow);
    void Remove(Borrow borrow);
    Task<Borrow?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Borrow>> GetAllAsync(CancellationToken cancellationToken = default);
}
