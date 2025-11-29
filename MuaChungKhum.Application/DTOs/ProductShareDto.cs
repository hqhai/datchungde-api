namespace MuaChungKhum.Application.DTOs;

public class ProductShareDto
{
    public string Id { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal ShareAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
