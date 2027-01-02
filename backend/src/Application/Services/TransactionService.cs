using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enum;
using Application.Services;

namespace Application.Services;

public class TransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly TransactionIdEncryptionService _transactionIdEncryptionService;

    public TransactionService(ITransactionRepository transactionRepository, TransactionIdEncryptionService transactionIdEncryptionService)
    {
        _transactionIdEncryptionService = transactionIdEncryptionService;
        _transactionRepository = transactionRepository;
    }

    public async Task<TransactionResponseDto> CreateTransactionAsync(
        Guid userId,
        CreateTransactionDto dto
        )
    {
        if(string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Description is required");

        if(string.IsNullOrWhiteSpace(dto.Category))
            throw new ArgumentException("Category is required");
        
        if(dto.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero");
        
        if(!Enum.TryParse<TransactionType>(
            dto.Type, true, out var transactionType) 
            || !Enum.IsDefined(transactionType))
        {
            throw new ArgumentException("Invalid transaction type");
        }

        var transaction = new Transaction
        {
            UserId = userId,
            Description = dto.Description,
            Amount = dto.Amount,
            Category = dto.Category,
            Type = transactionType,
            TransactionDate = dto.TransactionDate,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction);

        return new TransactionResponseDto
        {
            Id = _transactionIdEncryptionService.Encrypt(transaction.Id),
            Description = transaction.Description,
            Amount = transaction.Amount,
            Category = transaction.Category,
            Type = transaction.Type.ToString(),
            TransactionDate = transaction.TransactionDate
        };
    }

    public async Task<List<TransactionResponseDto>> GetTransactionsAsync(Guid userId)
    {
        var transactions = await _transactionRepository
            .GetAllByUserIdAsync(userId);

        return transactions.Select(t => new TransactionResponseDto
        {
            Id = _transactionIdEncryptionService.Encrypt(t.Id),
            Description = t.Description,
            Amount = t.Amount,
            Category = t.Category,
            Type = t.Type.ToString(),
            TransactionDate = t.TransactionDate
        }).ToList();
    }

    public async Task<TransactionResponseDto?> GetTransactionByIdAsync(Guid userId, string transactionId)
    {

        var id = _transactionIdEncryptionService.Decrypt(transactionId);

        Console.WriteLine($"Encrypted ID: {transactionId}");
        Console.WriteLine($"Decrypted ID: {id}");
        Console.WriteLine($"User ID: {userId}");

        var transaction = await _transactionRepository
            .GetByIdAsync(id, userId);

        if (transaction == null)
            return null;

        return new TransactionResponseDto
        {
            Id = _transactionIdEncryptionService.Encrypt(transaction.Id),
            Description = transaction.Description,
            Amount = transaction.Amount,
            Category = transaction.Category,
            Type = transaction.Type.ToString(),
            TransactionDate = transaction.TransactionDate
        };
    }

    public async Task<TransactionResponseDto?> UpdateTransactionAsync(
        Guid userId,
        string transactionId,
        UpdateTransactionDto dto)
    {

        var id = _transactionIdEncryptionService.Decrypt(transactionId);

        var transaction = await _transactionRepository
            .GetByIdAsync(id, userId);

        if (transaction == null)
            return null;

        if (string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Description is required.");

        if (string.IsNullOrWhiteSpace(dto.Category))
            throw new ArgumentException("Category is required.");

        if (dto.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (!Enum.TryParse<TransactionType>(
            dto.Type, true, out var transactionType)
            || !Enum.IsDefined(transactionType))
        {
            throw new ArgumentException("Invalid transaction type.");
        }

        transaction.Description = dto.Description;
        transaction.Amount = dto.Amount;
        transaction.Category = dto.Category;
        transaction.Type = transactionType;
        transaction.TransactionDate = dto.TransactionDate;

        await _transactionRepository.UpdateAsync(transaction);

        return new TransactionResponseDto
        {
            Id = _transactionIdEncryptionService.Encrypt(transaction.Id),
            Description = transaction.Description,
            Amount = transaction.Amount,
            Category = transaction.Category,
            Type = transaction.Type.ToString(),
            TransactionDate = transaction.TransactionDate
        };
    }

    public async Task<bool> DeleteTransactionAsync(
        Guid userId,
        string transactionId)
    {
        var id = _transactionIdEncryptionService.Decrypt(transactionId);

        var transaction = await _transactionRepository
            .GetByIdAsync(id, userId);

        if (transaction == null)
            return false;

        await _transactionRepository.DeleteAsync(transaction);

        return true;
    }
    
}