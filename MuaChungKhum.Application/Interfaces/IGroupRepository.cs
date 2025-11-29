using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IGroupRepository
{
    Task<Group?> GetByIdAsync(string id);
    Task<IEnumerable<Group>> GetAllAsync();
    Task<IEnumerable<Group>> GetByCreatorIdAsync(string creatorId);
    Task<Group> CreateAsync(Group group);
    Task<Group?> UpdateAsync(Group group);
    Task<bool> DeleteAsync(string id);
}
