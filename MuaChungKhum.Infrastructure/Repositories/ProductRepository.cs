using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MongoDbContext _context;

    public ProductRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(string id)
    {
        return await _context.Products
            .Find(p => p.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Product>> GetBySessionIdAsync(string sessionId)
    {
        return await _context.Products
            .Find(p => p.SessionId == sessionId)
            .SortBy(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.CreatedAt = DateTime.UtcNow;
        await _context.Products.InsertOneAsync(product);
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        await _context.Products.ReplaceOneAsync(
            p => p.Id == product.Id,
            product
        );
        return product;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.Products.DeleteOneAsync(p => p.Id == id);
        return result.DeletedCount > 0;
    }
}
