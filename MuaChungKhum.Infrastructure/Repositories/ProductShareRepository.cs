using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class ProductShareRepository : IProductShareRepository
{
    private readonly MongoDbContext _context;

    public ProductShareRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<ProductShare?> GetByIdAsync(string id)
    {
        return await _context.ProductShares
            .Find(ps => ps.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProductShare>> GetByProductIdAsync(string productId)
    {
        return await _context.ProductShares
            .Find(ps => ps.ProductId == productId)
            .SortBy(ps => ps.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<ProductShare>> GetBySessionIdAsync(string sessionId)
    {
        // First get all products in the session
        var products = await _context.Products
            .Find(p => p.SessionId == sessionId)
            .ToListAsync();

        var productIds = products.Select(p => p.Id).ToList();

        // Then get all shares for those products
        return await _context.ProductShares
            .Find(ps => productIds.Contains(ps.ProductId))
            .ToListAsync();
    }

    public async Task<ProductShare> CreateAsync(ProductShare productShare)
    {
        productShare.CreatedAt = DateTime.UtcNow;
        await _context.ProductShares.InsertOneAsync(productShare);
        return productShare;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.ProductShares.DeleteOneAsync(ps => ps.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteByProductIdAsync(string productId)
    {
        var result = await _context.ProductShares.DeleteManyAsync(ps => ps.ProductId == productId);
        return result.DeletedCount > 0;
    }
}
