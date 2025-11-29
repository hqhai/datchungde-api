using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class UserRepository : BaseRepository<MongoUser>, IUserRepository
{
    public UserRepository(MongoDbContext context) : base(context, "Users")
    {
    }

    public async Task<MongoUser?> GetByEmailAsync(string email)
    {
        var normalizedEmail = email.ToUpperInvariant();
        return await _collection
            .Find(u => u.NormalizedEmail == normalizedEmail)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var normalizedEmail = email.ToUpperInvariant();
        var count = await _collection
            .CountDocumentsAsync(u => u.NormalizedEmail == normalizedEmail);
        return count > 0;
    }
}
