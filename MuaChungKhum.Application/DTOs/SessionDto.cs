namespace MuaChungKhum.Application.DTOs;

public class SessionDto
{
    public string Id { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BuyerId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Optional nested data
    public List<ProductDto>? Products { get; set; }
    public decimal? TotalAmount { get; set; }
    public GroupDto? Group { get; set; }
    public UserDto? Buyer { get; set; }
}
