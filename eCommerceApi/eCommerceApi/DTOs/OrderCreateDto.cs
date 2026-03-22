namespace eCommerceApi.DTOs;

public class OrderCreateDto
{
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int ItemID { get; set; }
    public int Quantity { get; set; }
}