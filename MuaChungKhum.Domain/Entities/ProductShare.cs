using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class ProductShare : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("productId")]
    public string ProductId { get; set; } = string.Empty;

    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("shareAmount")]
    public decimal ShareAmount { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties - removed for MongoDB since they're handled differently
    // public Product Product { get; set; } = null!;
    // public User User { get; set; } = null!;
}