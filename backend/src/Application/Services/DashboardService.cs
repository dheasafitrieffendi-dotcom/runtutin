using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Application.DTOs.Dashboard;

namespace Application.Services;

public class DashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(
        IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        Guid userId,
        int? month,
        int? year)
    {
        return await _dashboardRepository.GetSummaryAsync(
            userId,
            month,
            year);
    }

    public async Task<MonthlyTrendDto> MonthlyTrendAsync(
        Guid userId,
        int? year
    )
    {
        return await _dashboardRepository.MonthlyTrend(
            userId,
            year
        );
    }

    public async Task<ExpenseByCategoryDto> ExpenseByCategoryAsync(
        Guid userId,
        int? month,
        int? year
    )
    {
        return await _dashboardRepository.ExpenseByCategory(
            userId,
            month,
            year
        );
    }
}