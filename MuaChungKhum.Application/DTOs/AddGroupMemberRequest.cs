namespace MuaChungKhum.Application.DTOs;

public class AddGroupMemberRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = "Member"; // Default to "Member"
}
