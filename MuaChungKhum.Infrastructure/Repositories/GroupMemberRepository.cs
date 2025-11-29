using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class GroupMemberRepository : IGroupMemberRepository
{
    private readonly MongoDbContext _context;

    public GroupMemberRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<GroupMember?> GetByIdAsync(string id)
    {
        return await _context.GroupMembers
            .Find(gm => gm.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<GroupMember?> GetByGroupAndUserAsync(string groupId, string userId)
    {
        return await _context.GroupMembers
            .Find(gm => gm.GroupId == groupId && gm.UserId == userId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<GroupMember>> GetByGroupIdAsync(string groupId)
    {
        return await _context.GroupMembers
            .Find(gm => gm.GroupId == groupId)
            .SortBy(gm => gm.JoinedAt)
            .ToListAsync();
    }

    public async Task<List<GroupMember>> GetByUserIdAsync(string userId)
    {
        return await _context.GroupMembers
            .Find(gm => gm.UserId == userId)
            .SortByDescending(gm => gm.JoinedAt)
            .ToListAsync();
    }

    public async Task<GroupMember> CreateAsync(GroupMember groupMember)
    {
        groupMember.JoinedAt = DateTime.UtcNow;
        await _context.GroupMembers.InsertOneAsync(groupMember);
        return groupMember;
    }

    public async Task<GroupMember> UpdateAsync(GroupMember groupMember)
    {
        await _context.GroupMembers.ReplaceOneAsync(
            gm => gm.Id == groupMember.Id,
            groupMember
        );
        return groupMember;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.GroupMembers.DeleteOneAsync(gm => gm.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteByGroupAndUserAsync(string groupId, string userId)
    {
        var result = await _context.GroupMembers.DeleteOneAsync(
            gm => gm.GroupId == groupId && gm.UserId == userId
        );
        return result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string groupId, string userId)
    {
        var count = await _context.GroupMembers.CountDocumentsAsync(
            gm => gm.GroupId == groupId && gm.UserId == userId
        );
        return count > 0;
    }
}
