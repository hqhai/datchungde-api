namespace MuaChungKhum.Application.DTOs;

public class DebtDto
{
    public string Id { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string DebtorId { get; set; } = string.Empty;
    public string CreditorId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Optional nested data
    public UserDto? Debtor { get; set; }
    public UserDto? Creditor { get; set; }
    public SessionDto? Session { get; set; }
}
