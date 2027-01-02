namespace Application.DTOs.Dashboard;

public class ExpenseByCategoryDto
{
    public decimal TotalExpense { get; set; }
    public List<ExpenseCategoryItemDto> Categories { get; set; } = [];
}

public class ExpenseCategoryItemDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}