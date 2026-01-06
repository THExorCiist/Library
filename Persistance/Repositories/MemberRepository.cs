using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryContext _context;
    private readonly ILogger<MemberRepository> _logger;

    public MemberRepository(LibraryContext context, ILogger<MemberRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        await _context.Members.AddAsync(member, cancellationToken);
    }

    public void Remove(Member member)
    {
        _context.Members.Remove(member);
    }

    public async Task<bool> ExistsByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
      return await _context.Members.AnyAsync(m=>m.PhoneNumber== phoneNumber);
    }

    public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
       return await _context.Members.AsNoTracking().ToListAsync();
    }

    public async Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Members.FirstOrDefaultAsync(m=>m.Id==id);
    }

    public async Task<Member?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        return await _context.Members.FirstOrDefaultAsync(m => m.PhoneNumber == phoneNumber);
    }

    public void Update(Member member)
    {
        _context.Members.Update(member);
    }
}
