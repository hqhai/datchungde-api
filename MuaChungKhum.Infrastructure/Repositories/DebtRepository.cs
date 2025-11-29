using MongoDB.Driver;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;
using MuaChungKhum.Infrastructure.Data;

namespace MuaChungKhum.Infrastructure.Repositories;

public class DebtRepository : IDebtRepository
{
    private readonly MongoDbContext _context;

    public DebtRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Debt?> GetByIdAsync(string id)
    {
        return await _context.Debts
            .Find(d => d.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Debt>> GetBySessionIdAsync(string sessionId)
    {
        return await _context.Debts
            .Find(d => d.SessionId == sessionId)
            .SortBy(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Debt>> GetByDebtorIdAsync(string debtorId)
    {
        return await _context.Debts
            .Find(d => d.DebtorId == debtorId)
            .SortByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Debt>> GetByCreditorIdAsync(string creditorId)
    {
        return await _context.Debts
            .Find(d => d.CreditorId == creditorId)
            .SortByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Debt>> GetByUserIdAsync(string userId)
    {
        // Get all debts where user is either debtor or creditor
        return await _context.Debts
            .Find(d => d.DebtorId == userId || d.CreditorId == userId)
            .SortByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<Debt> CreateAsync(Debt debt)
    {
        debt.CreatedAt = DateTime.UtcNow;
        await _context.Debts.InsertOneAsync(debt);
        return debt;
    }

    public async Task<Debt> UpdateAsync(Debt debt)
    {
        await _context.Debts.ReplaceOneAsync(
            d => d.Id == debt.Id,
            debt
        );
        return debt;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _context.Debts.DeleteOneAsync(d => d.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteBySessionIdAsync(string sessionId)
    {
        var result = await _context.Debts.DeleteManyAsync(d => d.SessionId == sessionId);
        return result.DeletedCount > 0;
    }
}
