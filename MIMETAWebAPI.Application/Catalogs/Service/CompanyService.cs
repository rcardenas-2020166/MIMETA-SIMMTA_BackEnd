using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllAsync()
        {
            var companies = await _companyRepository.GetAllAsync();
            return companies.Select(c => new CompanyDto
            {
                CompanyId = c.CompanyId,
                CompanyBusinessName = c.CompanyBusinessName,
                CompanyName = c.CompanyName,
                CompanyAddress = c.CompanyAddress,
                CompanyPhone = c.CompanyPhone,
                CompanyEmail = c.CompanyEmail,
                CompanyImagePath = c.CompanyImagePath,
                CompanyCurrency = c.CompanyCurrency,
                CompanyNIT = c.CompanyNIT,
                CompanyState = c.CompanyState,
                CompanyDateCreated = c.CompanyDateCreated,
                CompanyDateModified = c.CompanyDateModified
            });
        }

        public async Task AddAsync(CompanyDto companyDto)
        {
            var newCompany = new Company
            {
                CompanyBusinessName = companyDto.CompanyBusinessName,
                CompanyName = companyDto.CompanyName,
                CompanyAddress = companyDto.CompanyAddress,
                CompanyPhone = companyDto.CompanyPhone,
                CompanyEmail = companyDto.CompanyEmail,
                CompanyImagePath = companyDto.CompanyImagePath,
                CompanyCurrency = companyDto.CompanyCurrency,
                CompanyNIT = companyDto.CompanyNIT,
                CompanyState = companyDto.CompanyState
            };

            await _companyRepository.AddAsync(newCompany);
        }

        public async Task DeleteAsync(IEnumerable<long> companyIds)
        {
            var companies = await _companyRepository.GetByIdsAsync(companyIds);
            if (companies == null || !companies.Any())
                throw new ApplicationException("No se encontraron Empresas para Eliminar.");
            await _companyRepository.DeleteRangeAsync(companies);
        }

        public async Task<CompanyDto?> GetByIdAsync(long companyId)
        {
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null) return null;

            return new CompanyDto
            {
                CompanyId = company.CompanyId,
                CompanyBusinessName = company.CompanyBusinessName,
                CompanyName = company.CompanyName,
                CompanyAddress = company.CompanyAddress,
                CompanyPhone = company.CompanyPhone,
                CompanyEmail = company.CompanyEmail,
                CompanyImagePath = company.CompanyImagePath,
                CompanyCurrency = company.CompanyCurrency,
                CompanyNIT = company.CompanyNIT,
                CompanyState = company.CompanyState,
                CompanyDateCreated = company.CompanyDateCreated,
                CompanyDateModified = company.CompanyDateModified
            };
        }

        public async Task UpdateAsync(long companyId, CompanyDto companyDto)
        {
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null)
                throw new ApplicationException("No se encontró la Emppresa para Actualizar.");

            company.CompanyBusinessName = companyDto.CompanyBusinessName;
            company.CompanyName = companyDto.CompanyName;
            company.CompanyAddress = companyDto.CompanyAddress;
            company.CompanyPhone = companyDto.CompanyPhone;
            company.CompanyEmail = companyDto.CompanyEmail;
            company.CompanyImagePath = companyDto.CompanyImagePath;
            company.CompanyCurrency = companyDto.CompanyCurrency;
            company.CompanyNIT = companyDto.CompanyNIT;
            company.CompanyState = companyDto.CompanyState;
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            company.CompanyDateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            await _companyRepository.UpdateAsync(company);
        }
    }
}
