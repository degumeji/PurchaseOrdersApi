namespace PurchaseOrders.Api.DTOs.Orders;

public class OrderResponseDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    public decimal Total { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = [];
}
