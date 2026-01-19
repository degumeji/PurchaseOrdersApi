using PurchaseOrders.Api.Data;
using PurchaseOrders.Api.DTOs;
using PurchaseOrders.Api.Entities;
using PurchaseOrders.Api.Services.Interfaces;
using PurchaseOrders.Api.Exceptions;

namespace PurchaseOrders.Api.Services.Implementations;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product> CreateAsync(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await Task.FromResult(_context.Products.ToList());

    public async Task<Product?> GetByIdAsync(int id)
        => await _context.Products.FindAsync(id);

    public async Task UpdateAsync(int id, ProductCreateDto dto)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new Exception("Product not found");

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new Exception("Product not found");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStockAsync(int productId, int stock)
    {
        var product = await _context.Products.FindAsync(productId);

        if (product == null)
            throw new BusinessException("Product not found");

        product.Stock = stock;

        await _context.SaveChangesAsync();
    }
}
