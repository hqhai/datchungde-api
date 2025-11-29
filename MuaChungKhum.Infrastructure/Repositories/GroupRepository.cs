using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class GroupRepository : IGroupRepository
{
    private readonly MongoDbContext _context;

    public GroupRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Group?> GetByIdAsync(string id)
    {
        return await _context.Groups
            .Find(g => g.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Group>> GetAllAsync()
    {
        return await _context.Groups
            .Find(_ => true)
            .ToListAsync();
    }

    public async Task<IEnumerable<Group>> GetByCreatorIdAsync(string creatorId)
    {
        return await _context.Groups
            .Find(g => g.CreatorId == creatorId)
            .ToListAsync();
    }

    public async Task<Group> CreateAsync(Group group)
    {
        await _context.Groups.InsertOneAsync(group);
        return group;
    }

    public async Task<Group?> UpdateAsync(Group group)
    {
        var result = await _context.Groups.ReplaceOneAsync(
            g => g.Id == group.Id,
            group
        );

        return result.ModifiedCount > 0 ? group : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.Groups.DeleteOneAsync(g => g.Id == id);
        return result.DeletedCount > 0;
    }
}
