using HoloHold.Domain.Entities;
using HoloHold.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace HoloHold.Infrastructure.Services
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CardDbContext _context;

        public CustomerRepository(CardDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetCustomerAsync(int customerId)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
        }

        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Email == email.Trim());
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() >= 0);
        }
    }
}
