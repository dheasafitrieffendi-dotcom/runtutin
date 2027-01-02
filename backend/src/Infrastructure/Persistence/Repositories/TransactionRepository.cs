using Infrastructure.Persistence.Context;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces;

namespace Infrastructure.Persistence.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }

    public Task<List<Transaction>> GetAllByUserIdAsync(Guid userId)
    {
        return _context.Transactions
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(Guid publicId, Guid userId)
    {
        return await _context.Transactions
            .FirstOrDefaultAsync(t =>
                t.PublicId == publicId &&
                t.UserId == userId);
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        _context.Transactions.Update(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Transaction transaction)
    {
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
    }

}