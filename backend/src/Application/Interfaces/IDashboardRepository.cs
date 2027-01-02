using Application.DTOs;
using Application.DTOs.Dashboard;

namespace Application.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryDto> GetSummaryAsync(
        Guid userId,
        int? month,
        int? year);

    Task<MonthlyTrendDto> MonthlyTrend(
        Guid userId,
        int? year);

    Task<ExpenseByCategoryDto> ExpenseByCategory(
        Guid userId,
        int? month,
        int? year);
}