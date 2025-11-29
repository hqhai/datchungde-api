using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class MongoUser : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("userName")]
    public string UserName { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("normalizedEmail")]
    public string NormalizedEmail { get; set; } = string.Empty;

    [BsonElement("normalizedUserName")]
    public string NormalizedUserName { get; set; } = string.Empty;

    [BsonElement("displayName")]
    public string? DisplayName { get; set; }

    [BsonElement("avatar")]
    public string? Avatar { get; set; }

    [BsonElement("provider")]
    public string? Provider { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("passwordHash")]
    public string? PasswordHash { get; set; }

    [BsonElement("securityStamp")]
    public string? SecurityStamp { get; set; }

    [BsonElement("lockoutEnabled")]
    public bool LockoutEnabled { get; set; } = true;

    [BsonElement("lockoutEnd")]
    public DateTime? LockoutEnd { get; set; }

    [BsonElement("accessFailedCount")]
    public int AccessFailedCount { get; set; } = 0;

    [BsonElement("emailConfirmed")]
    public bool EmailConfirmed { get; set; } = false;

    [BsonElement("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [BsonElement("phoneNumberConfirmed")]
    public bool PhoneNumberConfirmed { get; set; } = false;

    [BsonElement("twoFactorEnabled")]
    public bool TwoFactorEnabled { get; set; } = false;
}