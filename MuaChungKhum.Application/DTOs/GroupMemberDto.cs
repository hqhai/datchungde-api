namespace MuaChungKhum.Application.DTOs;

public class GroupMemberDto
{
    public string Id { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "Admin" or "Member"
    public DateTime JoinedAt { get; set; }

    // Optional nested data
    public UserDto? User { get; set; }
}
