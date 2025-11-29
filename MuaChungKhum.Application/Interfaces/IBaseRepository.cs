using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IBaseRepository<T> where T : IEntity
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(string id);
}
