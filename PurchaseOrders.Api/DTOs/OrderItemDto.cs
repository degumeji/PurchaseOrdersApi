using System.ComponentModel.DataAnnotations;

namespace PurchaseOrders.Api.DTOs;

public class OrderItemCreateDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}
