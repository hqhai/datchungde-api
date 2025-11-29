namespace MuaChungKhum.Application.DTOs;

public class ProductDto
{
    public string Id { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => Price * Quantity;
    public DateTime CreatedAt { get; set; }

    // Optional nested data
    public List<ProductShareDto>? Shares { get; set; }
}
