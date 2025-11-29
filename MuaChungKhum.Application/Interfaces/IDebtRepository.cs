using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IDebtRepository
{
    Task<Debt?> GetByIdAsync(string id);
    Task<List<Debt>> GetBySessionIdAsync(string sessionId);
    Task<List<Debt>> GetByDebtorIdAsync(string debtorId);
    Task<List<Debt>> GetByCreditorIdAsync(string creditorId);
    Task<List<Debt>> GetByUserIdAsync(string userId); // Get all debts where user is either debtor or creditor
    Task<Debt> CreateAsync(Debt debt);
    Task<Debt> UpdateAsync(Debt debt);
    Task<bool> DeleteAsync(string id);
    Task<bool> DeleteBySessionIdAsync(string sessionId);
}
