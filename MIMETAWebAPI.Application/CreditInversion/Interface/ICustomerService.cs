using MIMETAWebAPI.Application.CreditInversion.DTO;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Application.CreditInversion.Interface
{
    public interface ICustomerService
    {
        Task<Customer?> GetByIdAsync(int customerId);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer> CreateAsync(SaveChangesDto createDto, int userId, int? agencyId = null);
        Task<bool> DeleteAsync(int customerId);

        Task<Customer> SaveChangesAsync(int? customerId, SaveChangesDto? changesDto, int userId, int? agencyId = null);
    }
}
