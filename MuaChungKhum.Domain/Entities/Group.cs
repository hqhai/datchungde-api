using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class Group : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("creatorId")]
    public string CreatorId { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties - removed for MongoDB since they're handled differently
    // public User Creator { get; set; } = null!;
    // public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
    // public ICollection<Session> Sessions { get; set; } = new List<Session>();
}