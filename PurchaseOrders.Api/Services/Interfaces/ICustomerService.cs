using PurchaseOrders.Api.DTOs;
using PurchaseOrders.Api.Entities;

namespace PurchaseOrders.Api.Services.Interfaces;

public interface ICustomerService
{
    Task<Customer> CreateAsync(CustomerCreateDto dto);
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
}
