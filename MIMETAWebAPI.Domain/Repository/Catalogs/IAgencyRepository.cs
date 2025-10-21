using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface IAgencyRepository
    {
        Task<IEnumerable<Agency>> GetAllAsync();
        Task<IEnumerable<Agency>> GetAllActivesAsync();
        Task<int> AddAsync(Agency agency, IEnumerable<AgencyBankAccount> agencyBankAccounts);
        Task<bool> ExistsAgency(Agency agency);
        Task<IEnumerable<Agency>> GetByIdsAsync(IEnumerable<int> agenciesIds);
        Task DeleteRangeAsync(IEnumerable<Agency> agencies);

    }
}
