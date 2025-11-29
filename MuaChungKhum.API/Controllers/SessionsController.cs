using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SessionsController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly ILogger<SessionsController> _logger;

    public SessionsController(IMediator mediator, ILogger<SessionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<SessionDto>> Create([FromBody] CreateSessionRequest request)
    {
        try
        {
            var buyerId = GetRequiredCurrentUserId();
            var command = new CreateSessionCommand(
                request.GroupId,
                request.Name,
                buyerId
            );

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            return StatusCode(500, new { message = "An error occurred while creating the session" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SessionDto>> GetById(string id)
    {
        try
        {
            var query = new GetSessionByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound(new { message = $"Session with ID {id} not found" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session by ID: {SessionId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the session" });
        }
    }

    [HttpGet("group/{groupId}")]
    public async Task<ActionResult<List<SessionDto>>> GetByGroupId(string groupId)
    {
        try
        {
            var query = new GetGroupSessionsQuery(groupId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for group: {GroupId}", groupId);
            return StatusCode(500, new { message = "An error occurred while retrieving sessions" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SessionDto>> Update(string id, [FromBody] UpdateSessionRequest request)
    {
        try
        {
            var command = new UpdateSessionCommand(id, request.Name, request.Status);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session: {SessionId}", id);
            return StatusCode(500, new { message = "An error occurred while updating the session" });
        }
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<SessionDto>> Complete(string id)
    {
        try
        {
            var command = new CompleteSessionCommand(id);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing session: {SessionId}", id);
            return StatusCode(500, new { message = "An error occurred while completing the session" });
        }
    }
}
