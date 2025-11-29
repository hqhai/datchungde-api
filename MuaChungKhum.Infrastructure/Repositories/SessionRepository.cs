using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly MongoDbContext _context;

    public SessionRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Session?> GetByIdAsync(string id)
    {
        return await _context.Sessions
            .Find(s => s.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Session>> GetByGroupIdAsync(string groupId)
    {
        return await _context.Sessions
            .Find(s => s.GroupId == groupId)
            .SortByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<Session> CreateAsync(Session session)
    {
        session.CreatedAt = DateTime.UtcNow;
        session.Status = "Active";
        await _context.Sessions.InsertOneAsync(session);
        return session;
    }

    public async Task<Session> UpdateAsync(Session session)
    {
        await _context.Sessions.ReplaceOneAsync(
            s => s.Id == session.Id,
            session
        );
        return session;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.Sessions.DeleteOneAsync(s => s.Id == id);
        return result.DeletedCount > 0;
    }
}
