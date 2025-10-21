using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Domain.Repository.CreditInversion
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int customerId);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer> CreateAsync(Customer customer);
        Task<Customer> UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(int customerId);
        Task<int> GetNextSequentialNumberAsync(string prefix, string customerTypeCode);
    }
}
