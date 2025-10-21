using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface IBankRepository
    {
        Task<IEnumerable<Bank>> GetAllAsync();
        Task<BankStateCounter> GetCounterBankStateAsync();
        Task AddAsync(Bank bank);
        Task<bool> ExistsByNameAsync(string bankName);
        Task<IEnumerable<Bank>> GetByIdsAsync(IEnumerable<int> bankIds);
        Task DeleteRangeAsync(IEnumerable<Bank> banks);
        Task<Bank?> GetByIdAsync(int bankId);
        Task UpdateAsync(Bank bank);
        Task<bool> ExistsByNameExcludingIdAsync(string bankName, int excludedBankId);
    }
}
