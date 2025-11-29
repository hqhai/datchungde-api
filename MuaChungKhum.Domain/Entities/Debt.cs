using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuaChungKhum.Domain.Entities;

public class Debt : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("sessionId")]
    public string SessionId { get; set; } = string.Empty;

    [BsonElement("debtorId")]
    public string DebtorId { get; set; } = string.Empty;

    [BsonElement("creditorId")]
    public string CreditorId { get; set; } = string.Empty;

    [BsonElement("amount")]
    public decimal Amount { get; set; }

    [BsonElement("isPaid")]
    public bool IsPaid { get; set; } = false;

    [BsonElement("paidAt")]
    public DateTime? PaidAt { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties - removed for MongoDB since they're handled differently
    // public Session Session { get; set; } = null!;
    // public User Debtor { get; set; } = null!;
    // public User Creditor { get; set; } = null!;
}