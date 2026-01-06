using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IMemberRepository
{
    Task AddAsync(Member member, CancellationToken cancellationToken = default);
    void Update(Member member);
    Task<Member?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken);
    void Remove(Member member);
    Task<bool> ExistsByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
