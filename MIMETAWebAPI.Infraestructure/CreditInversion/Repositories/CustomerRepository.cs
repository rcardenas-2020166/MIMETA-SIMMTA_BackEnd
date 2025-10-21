using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;
using MIMETAWebAPI.Domain.Repository.CreditInversion;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.CreditInversion.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(int customerId)
        {
            return await _context.Customer
                    .Include(c => c.CustomerIdentification)
                        .ThenInclude(ci => ci.InstitutionDocument)
                    .Include(c => c.CustomerResidence)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }


        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customer
                .Include(c => c.UserCreated)
                .Include(c => c.UserModified)
                .Include(c => c.Agency)
                .OrderByDescending(c => c.CustomerId)
                .ToListAsync();
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            _context.Customer.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> UpdateAsync(Customer customer)
        {
            customer.DateModified = DateTime.Now;
            _context.Customer.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> DeleteAsync(int customerId)
        {
            var customer = await _context.Customer.FindAsync(customerId);
            if (customer == null) return false;
            customer.State = "I";
            _context.Customer.Update(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetNextSequentialNumberAsync(string prefix, string customerTypeCode)
        {
            var lastCode = await _context.Customer
                .Where(c => c.CustomerCode.StartsWith(prefix) &&
                            c.CustomerCode.EndsWith(customerTypeCode))
                .OrderByDescending(c => c.CustomerCode)
                .Select(c => c.CustomerCode)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastCode))
            {
                return 1;
            }
            var sequentialPart = lastCode.Substring(7, 3);
            return int.TryParse(sequentialPart, out var sequentialNumber)
                ? sequentialNumber + 1
                : 1;
        }
    }
}
