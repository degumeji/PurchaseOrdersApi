using PurchaseOrders.Api.DTOs.Orders;
using PurchaseOrders.Api.Entities;

namespace PurchaseOrders.Api.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateAsync(OrderCreateDto dto);
        Task<List<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
    }
}
