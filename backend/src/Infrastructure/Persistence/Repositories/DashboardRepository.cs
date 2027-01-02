
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Application.DTOs;
using Application.DTOs.Dashboard;
using Application.Interfaces;
using Domain.Enum;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        Guid userId,
        int? month,
        int? year)
    {
        var query = _context.Transactions
            .Where(t => t.UserId == userId);

        if (month.HasValue && year.HasValue)
        {
            query = query.Where(t =>
                t.TransactionDate.Month == month.Value &&
                t.TransactionDate.Year == year.Value);
        }

        var summary = await query
            .GroupBy(t => t.UserId)
            .Select(g => new DashboardSummaryDto
            {
                TotalIncome = g
                    .Where(t => t.Type == TransactionType.Income)
                    .Sum(t => (decimal?)t.Amount) ?? 0,

                TotalExpense = g
                    .Where(t => t.Type == TransactionType.Expense)
                    .Sum(t => (decimal?)t.Amount) ?? 0
            })
            .FirstOrDefaultAsync();

        summary ??= new DashboardSummaryDto();

        summary.TotalBalance =
            summary.TotalIncome - summary.TotalExpense;

        return summary;
    }

    public async Task<MonthlyTrendDto> MonthlyTrend (
        Guid userId,
        int? year
    )
    {
        var selectedYear = year ?? DateTime.UtcNow.Year;

        // 2. Ambil transaksi milik user pada tahun tersebut
        var startDate = new DateTime(
            selectedYear, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var endDate = startDate.AddYears(1);

        var query = _context.Transactions
            .Where(t =>
                t.UserId == userId &&
                t.TransactionDate >= startDate &&
                t.TransactionDate < endDate);

        // 3. Group transaksi berdasarkan bulan
        var monthlyData = await query
            .GroupBy(t => t.TransactionDate.Month)
            .Select(g => new
            {
                Month = g.Key,

                Income = g
                    .Where(t => t.Type == TransactionType.Income)
                    .Sum(t => (decimal?)t.Amount) ?? 0,

                Expense = g
                    .Where(t => t.Type == TransactionType.Expense)
                    .Sum(t => (decimal?)t.Amount) ?? 0
            })
            .ToListAsync();

        // 4. Bentuk output 12 bulan
        var result = Enumerable.Range(1, 12)
            .Select(month =>
            {
                var data = monthlyData
                    .FirstOrDefault(x => x.Month == month);

                return new MonthlyTrendItemDto
                {
                    Month = month,
                    MonthName = new DateTime(
                        selectedYear, month, 1
                    ).ToString("MMM", 
                        System.Globalization.CultureInfo.InvariantCulture),

                    Income = data?.Income ?? 0,
                    Expense = data?.Expense ?? 0
                };
            })
            .ToList();

        // 5. Return DTO
        return new MonthlyTrendDto
        {
            Year = selectedYear,
            Data = result
        };
    }

    public async Task<ExpenseByCategoryDto> ExpenseByCategory (
        Guid userId,
        int? month,
        int? year        
    )
    {

        var query = _context.Transactions
            .Where(t => t.UserId == userId);

        if (month.HasValue && year.HasValue)
        {
            query = query.Where(t =>
                t.TransactionDate.Month == month.Value &&
                t.TransactionDate.Year == year.Value);
        }        

        var totalExpense = query
            .Where(t => t.Type == TransactionType.Expense)
                    .Sum(t => (decimal?)t.Amount) ?? 0;

        var category =  await query
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .Select(g => new ExpenseCategoryItemDto
            {
                Category = g.Key,
                Amount = g.Sum(t => t.Amount),
                Percentage = totalExpense == 0
                    ? 0
                    : Math.Round(
                        (g.Sum(t => t.Amount) / totalExpense) * 100,
                        2)
            })
            .ToListAsync();

        return new ExpenseByCategoryDto
        {
            TotalExpense = totalExpense,
            Categories = category
        };
    }
}
