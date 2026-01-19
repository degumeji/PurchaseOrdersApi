using System.ComponentModel.DataAnnotations;

namespace PurchaseOrders.Api.DTOs.Orders
{
    public class OrderCreateDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public List<OrderItemCreateDto> OrderItems { get; set; } = new();
    }
}
