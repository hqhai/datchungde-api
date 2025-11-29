using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class Session : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("groupId")]
    public string GroupId { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("buyerId")]
    public string BuyerId { get; set; } = string.Empty;

    [BsonElement("status")]
    public string Status { get; set; } = "Active"; // Active, Completed, Cancelled

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("completedAt")]
    public DateTime? CompletedAt { get; set; }

    // Navigation properties - removed for MongoDB since they're handled differently
    // public Group Group { get; set; } = null!;
    // public User Buyer { get; set; } = null!;
    // public ICollection<Product> Products { get; set; } = new List<Product>();
    // public ICollection<Debt> Debts { get; set; } = new List<Debt>();
}