using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IUserRepository : IBaseRepository<MongoUser>
{
    Task<MongoUser?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
