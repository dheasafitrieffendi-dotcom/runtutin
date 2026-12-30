using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // GET: api/transaction
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Temporary user ID for development
        // later, this will come from JWT authentication
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var transaction = await _transactionService
            .GetTransactionsAsync(userId);
        return Ok(transaction);

    }

    // GET: api/transaction/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();

        var transaction = await _transactionService
            .GetTransactionByIdAsync(userId, id);

        if (transaction == null)
            return NotFound();

        return Ok(transaction);
    }    

    private Guid GetUserId()
    {
        Console.WriteLine($"IsAuthenticated: {User.Identity?.IsAuthenticated}");

        foreach (var claim in User.Claims)
        {
            Console.WriteLine($"{claim.Type} = {claim.Value}");
        }

        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier
        )?.Value;

        Console.WriteLine($"User ID Claim: {userIdClaim}");

        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Invalid user ID");

        return userId;
    }

    // POST: api/transaction
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTransactionDto dto
    )
    {
        var userId = GetUserId();
        
        try
        {
            var result = await _transactionService
            .CreateTransactionAsync(userId, dto);
            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    id = result.Id
                },
        result
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/transaction/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTransactionDto dto
    )
    {
        var userId = GetUserId();

        try
        {
            var result = await _transactionService
                .UpdateTransactionAsync(userId, id, dto);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/transaction/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();

        var result = await _transactionService
            .DeleteTransactionAsync(userId, id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}