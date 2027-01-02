using Domain.Entities;

namespace Application.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<List<Transaction>> GetAllByUserIdAsync( Guid userId);

    Task<Transaction?> GetByIdAsync(Guid publicId, Guid userId);

    Task UpdateAsync(Transaction transaction);

    Task DeleteAsync(Transaction transaction);
}