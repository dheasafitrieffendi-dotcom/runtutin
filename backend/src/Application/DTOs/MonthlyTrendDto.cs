namespace Application.DTOs.Dashboard;

public class MonthlyTrendDto
{
    public int Year { get; set; }
    public List<MonthlyTrendItemDto> Data { get; set; } = [];
}

public class MonthlyTrendItemDto
{
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
}