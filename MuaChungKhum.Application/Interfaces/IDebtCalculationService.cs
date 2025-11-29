using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Interfaces;

public interface IDebtCalculationService
{
    /// <summary>
    /// Calculate debts for a session based on product shares
    /// </summary>
    Task<List<Debt>> CalculateSessionDebtsAsync(string sessionId);
}
