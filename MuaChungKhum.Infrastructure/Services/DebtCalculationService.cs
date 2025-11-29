using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Infrastructure.Services;

public class DebtCalculationService : IDebtCalculationService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IProductShareRepository _productShareRepository;
    private readonly IDebtRepository _debtRepository;

    public DebtCalculationService(
        ISessionRepository sessionRepository,
        IProductShareRepository productShareRepository,
        IDebtRepository debtRepository)
    {
        _sessionRepository = sessionRepository;
        _productShareRepository = productShareRepository;
        _debtRepository = debtRepository;
    }

    /// <summary>
    /// Calculate debts for a session based on product shares
    /// Algorithm:
    /// 1. Get the session and its buyer (creditor)
    /// 2. Get all product shares for the session
    /// 3. Group shares by user (debtor) and sum their amounts
    /// 4. Create debt records: Each user owes the buyer their total share amount
    /// 5. Skip creating debt for the buyer themselves
    /// </summary>
    public async Task<List<Debt>> CalculateSessionDebtsAsync(string sessionId)
    {
        // 1. Get the session
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null)
        {
            throw new InvalidOperationException($"Session with ID {sessionId} not found");
        }

        // 2. Clear existing debts for this session
        await _debtRepository.DeleteBySessionIdAsync(sessionId);

        // 3. Get all product shares for the session
        var productShares = await _productShareRepository.GetBySessionIdAsync(sessionId);

        if (productShares.Count == 0)
        {
            // No shares, no debts to calculate
            return new List<Debt>();
        }

        // 4. Group shares by user and calculate total amount each user owes
        var userDebts = productShares
            .GroupBy(ps => ps.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                TotalAmount = g.Sum(ps => ps.ShareAmount)
            })
            .ToList();

        // 5. Create debt records
        var debts = new List<Debt>();

        foreach (var userDebt in userDebts)
        {
            // Skip if the user is the buyer (buyer doesn't owe themselves)
            if (userDebt.UserId == session.BuyerId)
            {
                continue;
            }

            // Create debt: User owes the buyer
            var debt = new Debt
            {
                SessionId = sessionId,
                DebtorId = userDebt.UserId,        // Who owes
                CreditorId = session.BuyerId,       // Who is owed (the buyer)
                Amount = userDebt.TotalAmount,
                IsPaid = false,
                CreatedAt = DateTime.UtcNow
            };

            var createdDebt = await _debtRepository.CreateAsync(debt);
            debts.Add(createdDebt);
        }

        return debts;
    }
}
