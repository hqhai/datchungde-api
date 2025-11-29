using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IProductShareRepository
{
    Task<ProductShare?> GetByIdAsync(string id);
    Task<List<ProductShare>> GetByProductIdAsync(string productId);
    Task<List<ProductShare>> GetBySessionIdAsync(string sessionId);
    Task<ProductShare> CreateAsync(ProductShare productShare);
    Task<bool> DeleteAsync(string id);
    Task<bool> DeleteByProductIdAsync(string productId);
}
