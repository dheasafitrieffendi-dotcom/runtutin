namespace Application.DTOs.Dashboard;

public class RecentTransactionDto
{
    public List<RecentTransactionItemDto> Transactions { get; set; } = [];
}

public class RecentTransactionItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
}