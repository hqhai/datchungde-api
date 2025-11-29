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
public class GroupsController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly ILogger<GroupsController> _logger;

    public GroupsController(IMediator mediator, ILogger<GroupsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get a group by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var query = new GetGroupByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(new { message = "Group not found" });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting group by ID: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Get all groups for the current user
    /// </summary>
    [HttpGet("my-groups")]
    public async Task<IActionResult> GetMyGroups()
    {
        try
        {
            var userId = GetRequiredCurrentUserId();
            var query = new GetUserGroupsQuery(userId);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user groups");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Create a new group
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupRequest request)
    {
        try
        {
            var creatorId = GetRequiredCurrentUserId();
            var command = new CreateGroupCommand(request.Name, creatorId);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating group");
            return StatusCode(500, new { message = "An error occurred while creating the group" });
        }
    }

    /// <summary>
    /// Update a group
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateGroupRequest request)
    {
        try
        {
            var command = new UpdateGroupCommand(id, request.Name);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating group: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred while updating the group" });
        }
    }

    /// <summary>
    /// Delete a group
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var command = new DeleteGroupCommand(id);
            var result = await _mediator.Send(command);

            return Ok(new { success = result, message = "Group deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting group: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the group" });
        }
    }

    /// <summary>
    /// Get all members of a group
    /// </summary>
    [HttpGet("{id}/members")]
    public async Task<IActionResult> GetMembers(string id)
    {
        try
        {
            var query = new GetGroupMembersQuery(id);
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting group members: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    /// <summary>
    /// Add a member to a group
    /// </summary>
    [HttpPost("{id}/members")]
    public async Task<IActionResult> AddMember(string id, [FromBody] AddGroupMemberRequest request)
    {
        try
        {
            var command = new AddGroupMemberCommand(id, request.UserId, request.Role);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding member to group: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred while adding the member" });
        }
    }

    /// <summary>
    /// Remove a member from a group
    /// </summary>
    [HttpDelete("{id}/members/{userId}")]
    public async Task<IActionResult> RemoveMember(string id, string userId)
    {
        try
        {
            var command = new RemoveGroupMemberCommand(id, userId);
            var result = await _mediator.Send(command);

            return Ok(new { success = result, message = "Member removed successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing member from group: {GroupId}, {UserId}", id, userId);
            return StatusCode(500, new { message = "An error occurred while removing the member" });
        }
    }

    /// <summary>
    /// Update a member's role in a group
    /// </summary>
    [HttpPut("{id}/members/{userId}/role")]
    public async Task<IActionResult> UpdateMemberRole(string id, string userId, [FromBody] UpdateMemberRoleRequest request)
    {
        try
        {
            var command = new UpdateGroupMemberRoleCommand(id, userId, request.Role);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member role: {GroupId}, {UserId}", id, userId);
            return StatusCode(500, new { message = "An error occurred while updating the member role" });
        }
    }
}

public record CreateGroupRequest(string Name);
public record UpdateMemberRoleRequest(string Role);
