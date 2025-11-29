using Microsoft.AspNetCore.Mvc;

namespace MuaChungKhum.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Get the current authenticated user's ID from JWT token
    /// </summary>
    protected string? GetCurrentUserId()
    {
        return User.FindFirst("sub")?.Value;
    }

    /// <summary>
    /// Get the current authenticated user's ID or throw if not found
    /// </summary>
    protected string GetRequiredCurrentUserId()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            throw new UnauthorizedAccessException("User not found in token");
        }
        return userId;
    }
}
