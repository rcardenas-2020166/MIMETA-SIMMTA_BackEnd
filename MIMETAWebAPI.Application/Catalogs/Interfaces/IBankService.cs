using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface IBankService
    {
        Task<IEnumerable<BankDto>> GetAllAsync();
        Task<BankStateCounter> GetCounterBankStateAsync();
        Task UpdateAsync(int bankId, BankDto bankDto);
        Task DeleteAsync(IEnumerable<int> bankIds);
        Task AddAsync(BankDto bankDto);
    }
}
