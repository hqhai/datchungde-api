using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(string id);
    Task<List<Session>> GetByGroupIdAsync(string groupId);
    Task<Session> CreateAsync(Session session);
    Task<Session> UpdateAsync(Session session);
    Task<bool> DeleteAsync(string id);
}
