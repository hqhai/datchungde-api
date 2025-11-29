using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(MongoUser user);
    int GetTokenExpiryMinutes();
}
