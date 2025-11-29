using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class Product : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("sessionId")]
    public string SessionId { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("quantity")]
    public int Quantity { get; set; } = 1;

    [BsonIgnore] // Calculated property not stored in MongoDB
    public decimal TotalPrice => Price * Quantity;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties - removed for MongoDB since they're handled differently
    // public Session Session { get; set; } = null!;
    // public ICollection<ProductShare> Shares { get; set; } = new List<ProductShare>();
}