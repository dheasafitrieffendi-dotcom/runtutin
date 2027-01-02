using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET	/api/dashboard/summary	Summary keuangan
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] int? month,
        [FromQuery] int? year)
    {
        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (month.HasValue != year.HasValue)
            return BadRequest(
                "Month and year must be provided together.");

        if (month is < 1 or > 12)
            return BadRequest("Month must be between 1 and 12.");

        if (year is < 2000 or > 9999)
            return BadRequest("Invalid year.");

        var result = await _dashboardService.GetSummaryAsync(
            userId,
            month,
            year);

        return Ok(result);
    }

    // GET	/api/dashboard/expense-by-category	Pengeluaran per kategori
    [HttpGet("expense-by-category")]
    public async Task<IActionResult> ExpenseByCategory(
        [FromQuery] int? month,
        [FromQuery] int? year
    )
    {
        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if(month.HasValue != year.HasValue)
        {
            return BadRequest(
                "Month and year must be provided together."
            );
        }

        if (month is < 1 or > 12)
            return BadRequest("Invalid month");
        if (year is < 2000 or > 9999)
            return BadRequest("Invalid year.");

        var result = await _dashboardService.ExpenseByCategoryAsync(
            userId,
            month,
            year);

        return Ok(result);
    }    
    // GET	/api/dashboard/monthly-trend	Tren pemasukan dan pengeluaran
    [HttpGet("monthly-trend")]
    public async Task<IActionResult> MonthlyTrend(
        [FromQuery] int? year
    )
    {
        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (year is < 2000 or > 9999)
            return BadRequest("Invalid year.");

        var result = await _dashboardService.MonthlyTrendAsync(
            userId,
            year);

        return Ok(result);
    }  
    // GET	/api/dashboard/recent-transactions	Transaksi terbaru
    [HttpGet("recent-transactions")]
    public async Task<IActionResult> RecentTransaction()
    {
        return Ok ();
    }      
}