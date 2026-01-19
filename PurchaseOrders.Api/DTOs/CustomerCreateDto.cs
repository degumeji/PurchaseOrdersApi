using System.ComponentModel.DataAnnotations;

namespace PurchaseOrders.Api.DTOs;

public class CustomerCreateDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
