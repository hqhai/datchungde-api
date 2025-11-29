using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IGroupMemberRepository
{
    Task<GroupMember?> GetByIdAsync(string id);
    Task<GroupMember?> GetByGroupAndUserAsync(string groupId, string userId);
    Task<List<GroupMember>> GetByGroupIdAsync(string groupId);
    Task<List<GroupMember>> GetByUserIdAsync(string userId);
    Task<GroupMember> CreateAsync(GroupMember groupMember);
    Task<GroupMember> UpdateAsync(GroupMember groupMember);
    Task<bool> DeleteAsync(string id);
    Task<bool> DeleteByGroupAndUserAsync(string groupId, string userId);
    Task<bool> ExistsAsync(string groupId, string userId);
}
