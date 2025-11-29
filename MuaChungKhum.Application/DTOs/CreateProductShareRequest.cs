namespace MuaChungKhum.Application.DTOs;

public class CreateProductShareRequest
{
    public string UserId { get; set; } = string.Empty;
    public decimal ShareAmount { get; set; }
}
