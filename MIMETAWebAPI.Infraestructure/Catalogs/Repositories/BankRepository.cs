using System.Data;
using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Navigation;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly AppDbContext _appDbContext;

        public BankRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<Bank>> GetAllAsync()
        {
            return await _appDbContext.Bank.ToListAsync();
        }

        public async Task<BankStateCounter> GetCounterBankStateAsync()
        {
            var banks = await _appDbContext.Bank.ToListAsync();

            return new BankStateCounter
            {
                Actives = banks.Count(b => b.BankState == 'A'),
                Inactives = banks.Count(b => b.BankState == 'I')
            };
        }

        public async Task AddAsync(Bank bank)
        {
            _appDbContext.Bank.Add(bank);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Bank>> GetByIdsAsync(IEnumerable<int> bankIds) 
        {
            return await _appDbContext.Bank
                .Where(b => bankIds.Contains(b.BankId))
                .ToListAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<Bank> banks) 
        {
            _appDbContext.Bank.RemoveRange(banks);
            foreach (var bank in banks) 
            {
                bank.BankState = 'I';
                _appDbContext.Bank.Update(bank);
            }
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Bank?> GetByIdAsync(int bankId) 
        {
            return await _appDbContext.Bank.FindAsync(bankId);
        }

        public async Task UpdateAsync(Bank bank) 
        {
            _appDbContext.Bank.Update(bank);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string bankName)
        {
            return await _appDbContext.Bank
                .AnyAsync(b => b.BankName.ToLower() == bankName.ToLower());
        }

        public async Task<bool> ExistsByNameExcludingIdAsync(string bankName, int excludedId)
        {
            return await _appDbContext.Bank
                .AnyAsync(b => b.BankName.ToLower() == bankName.ToLower() && b.BankId != excludedId);
        }
    }
}
