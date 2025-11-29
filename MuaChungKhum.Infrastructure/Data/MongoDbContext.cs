using MongoDB.Driver;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Infrastructure.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoClient mongoClient, string databaseName)
    {
        _database = mongoClient.GetDatabase(databaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }

    // Collections for all entities
    public IMongoCollection<MongoUser> Users => _database.GetCollection<MongoUser>("Users");
    public IMongoCollection<Group> Groups => _database.GetCollection<Group>("Groups");
    public IMongoCollection<GroupMember> GroupMembers => _database.GetCollection<GroupMember>("GroupMembers");
    public IMongoCollection<Session> Sessions => _database.GetCollection<Session>("Sessions");
    public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
    public IMongoCollection<ProductShare> ProductShares => _database.GetCollection<ProductShare>("ProductShares");
    public IMongoCollection<Debt> Debts => _database.GetCollection<Debt>("Debts");

    // Method to create indexes if needed
    public void CreateIndexes()
    {
        // Create unique index for GroupMember (GroupId, UserId)
        var groupMemberKeys = Builders<GroupMember>.IndexKeys
            .Ascending(g => g.GroupId)
            .Ascending(g => g.UserId);

        var groupMemberIndexModel = new CreateIndexModel<GroupMember>(groupMemberKeys,
            new CreateIndexOptions { Unique = true });

        GroupMembers.Indexes.CreateOne(groupMemberIndexModel);

        // Add other indexes as needed
        var groupKeys = Builders<Group>.IndexKeys.Ascending(g => g.CreatorId);
        Groups.Indexes.CreateOne(new CreateIndexModel<Group>(groupKeys));

        var sessionKeys = Builders<Session>.IndexKeys.Ascending(s => s.GroupId);
        Sessions.Indexes.CreateOne(new CreateIndexModel<Session>(sessionKeys));

        var productKeys = Builders<Product>.IndexKeys.Ascending(p => p.SessionId);
        Products.Indexes.CreateOne(new CreateIndexModel<Product>(productKeys));
    }
}