using System.ComponentModel.DataAnnotations;

namespace PurchaseOrders.Api.DTOs;

public class ProductStockUpdateDto
{
    [Required]
    public int Stock { get; set; }
}
