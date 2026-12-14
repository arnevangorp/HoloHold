using HoloHold.Domain.Entities;

namespace HoloHold.Infrastructure.Services
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetCustomerByEmailAsync(string email);
        void AddCustomer(Customer customer);
        Task<bool> SaveChangesAsync();
    }
}
