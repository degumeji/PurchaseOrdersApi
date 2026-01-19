using PurchaseOrders.Api.DTOs;
using PurchaseOrders.Api.Entities;

namespace PurchaseOrders.Api.Services.Interfaces;

public interface IProductService
{
    Task<Product> CreateAsync(ProductCreateDto dto);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task UpdateAsync(int id, ProductCreateDto dto);
    Task DeleteAsync(int id);
    Task UpdateStockAsync(int productId, int stock);
}
