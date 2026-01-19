using Microsoft.EntityFrameworkCore;
using PurchaseOrders.Api.Data;
using PurchaseOrders.Api.DTOs.Orders;
using PurchaseOrders.Api.Entities;
using PurchaseOrders.Api.Services.Interfaces;

using AutoMapper;

namespace PurchaseOrders.Api.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<OrderResponseDto> CreateAsync(OrderCreateDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
            {
                Console.WriteLine("❌ Customer NOT FOUND");
                throw new Exception("Customer not found");
            }            

            var order = new Order
            {
                CustomerId = customer.Id,
                OrderDate = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in dto.OrderItems)
            {                
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    Console.WriteLine("❌ Product NOT FOUND");
                    throw new Exception($"Product not found: {item.ProductId}");
                }                

                if (product.Stock < item.Quantity)
                {
                    Console.WriteLine("❌ Stock insuficiente");
                    throw new Exception($"Insufficient stock for {product.Name}");
                }

                product.Stock -= item.Quantity;                

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                total += orderItem.Quantity * orderItem.UnitPrice;                

                order.Items.Add(orderItem);
            }

            order.Total = total;                    
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();            

            return _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();            
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
