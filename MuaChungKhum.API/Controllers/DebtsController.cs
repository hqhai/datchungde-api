using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DebtsController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly ILogger<DebtsController> _logger;

    public DebtsController(IMediator mediator, ILogger<DebtsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Calculate debts for a session based on product shares
    /// </summary>
    [HttpPost("sessions/{sessionId}/calculate")]
    public async Task<IActionResult> CalculateSessionDebts(string sessionId)
    {
        try
        {
            var command = new CalculateSessionDebtsCommand(sessionId);
            var result = await _mediator.Send(command);

            return Ok(new {
                message = "Debts calculated successfully",
                debts = result,
                totalDebts = result.Count
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating debts for session: {SessionId}", sessionId);
            return StatusCode(500, new { message = "An error occurred while calculating debts" });
        }
    }

    /// <summary>
    /// Get all debts for a session
    /// </summary>
    [HttpGet("sessions/{sessionId}")]
    public async Task<IActionResult> GetSessionDebts(string sessionId)
    {
        try
        {
            var query = new GetSessionDebtsQuery(sessionId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting debts for session: {SessionId}", sessionId);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Get debt summary for a user (all debts across all sessions)
    /// </summary>
    [HttpGet("users/{userId}/summary")]
    public async Task<IActionResult> GetUserDebtSummary(string userId)
    {
        try
        {
            var query = new GetUserDebtsQuery(userId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting debt summary for user: {UserId}", userId);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Get debt summary for current authenticated user
    /// </summary>
    [HttpGet("my-summary")]
    public async Task<IActionResult> GetMyDebtSummary()
    {
        try
        {
            var userId = GetRequiredCurrentUserId();
            var query = new GetUserDebtsQuery(userId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting debt summary for current user");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Mark a debt as paid
    /// </summary>
    [HttpPut("{debtId}/mark-paid")]
    public async Task<IActionResult> MarkAsPaid(string debtId)
    {
        try
        {
            var command = new MarkDebtAsPaidCommand(debtId);
            var result = await _mediator.Send(command);

            return Ok(new { message = "Debt marked as paid successfully", debt = result });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking debt as paid: {DebtId}", debtId);
            return StatusCode(500, new { message = "An error occurred while marking the debt as paid" });
        }
    }
}
