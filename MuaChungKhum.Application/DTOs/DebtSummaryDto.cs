namespace MuaChungKhum.Application.DTOs;

public class DebtSummaryDto
{
    public string UserId { get; set; } = string.Empty;
    public decimal TotalOwed { get; set; }       // Total amount user owes to others
    public decimal TotalOwedTo { get; set; }     // Total amount others owe to user
    public decimal NetBalance { get; set; }      // Positive = user is owed money, Negative = user owes money
    public List<DebtDto> DebtsOwed { get; set; } = new();       // Debts user owes
    public List<DebtDto> DebtsOwedToUser { get; set; } = new(); // Debts owed to user
}
