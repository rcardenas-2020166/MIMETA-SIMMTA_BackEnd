using MIMETAWebAPI.Application.Catalogs.DTO;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetAllAsync();
        Task AddAsync(CompanyDto companyDto);
        Task DeleteAsync(IEnumerable<long> companyIds);
        Task<CompanyDto?> GetByIdAsync(long companyId);
        Task UpdateAsync(long companyId, CompanyDto companyDto);
    }
}
