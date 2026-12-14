using HoloHold.Domain.Entities;

namespace HoloHold.Infrastructure.Services
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetCustomerAsync(int customerId);
        Task<Customer?> GetCustomerByEmailAsync(string email);
        void AddCustomer(Customer customer);
        Task<bool> SaveChangesAsync();
    }
}
