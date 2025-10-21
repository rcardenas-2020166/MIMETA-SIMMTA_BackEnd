using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetAllAsync();
        Task AddAsync(Company company);
        Task<IEnumerable<Company>> GetByIdsAsync(IEnumerable<long> companyIds);
        Task DeleteRangeAsync(IEnumerable<Company> companies);
        Task<Company?> GetByIdAsync(long companyId);
        Task UpdateAsync(Company company);
    }
}
