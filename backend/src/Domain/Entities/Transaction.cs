using Domain.Enum;

namespace Domain.Entities;

public class Transaction
{
    public long Id { get; set;}
    public Guid PublicId { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Category { get; set; } = string.Empty;

    public TransactionType Type { get; set; }

    public DateTime TransactionDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public User User { get; set; } = null!;
}