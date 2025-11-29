namespace MuaChungKhum.Application.DTOs;

public class GroupDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CreatorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Members of this group
    public List<GroupMemberDto> Members { get; set; } = new();
}
