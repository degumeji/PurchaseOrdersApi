using PurchaseOrders.Api.Data;
using PurchaseOrders.Api.DTOs;
using PurchaseOrders.Api.Entities;
using PurchaseOrders.Api.Services.Interfaces;

namespace PurchaseOrders.Api.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Customer> CreateAsync(CustomerCreateDto dto)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
        => await Task.FromResult(_context.Customers.ToList());

    public async Task<Customer?> GetByIdAsync(int id)
        => await _context.Customers.FindAsync(id);
}
