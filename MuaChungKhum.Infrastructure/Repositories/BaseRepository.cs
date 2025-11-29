using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
{
    protected readonly IMongoCollection<T> _collection;

    public BaseRepository(MongoDbContext context, string collectionName)
    {
        _collection = context.GetCollection<T>(collectionName);
    }

    public virtual async Task<T?> GetByIdAsync(string id)
    {
        return await _collection.Find(e => e.Id == id).FirstOrDefaultAsync();
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        // If CreatedAt property exists, set it to UtcNow
        var createdAtProp = typeof(T).GetProperty("CreatedAt");
        if (createdAtProp != null && createdAtProp.PropertyType == typeof(DateTime))
        {
            createdAtProp.SetValue(entity, DateTime.UtcNow);
        }

        await _collection.InsertOneAsync(entity);
        return entity;
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        // If UpdatedAt property exists, set it to UtcNow
        var updatedAtProp = typeof(T).GetProperty("UpdatedAt");
        if (updatedAtProp != null && (updatedAtProp.PropertyType == typeof(DateTime?) || updatedAtProp.PropertyType == typeof(DateTime)))
        {
            updatedAtProp.SetValue(entity, DateTime.UtcNow);
        }

        await _collection.ReplaceOneAsync(e => e.Id == entity.Id, entity);
        return entity;
    }

    public virtual async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(e => e.Id == id);
        return result.DeletedCount > 0;
    }
}
