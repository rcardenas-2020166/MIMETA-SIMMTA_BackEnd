using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _appDbContext;

        public CompanyRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _appDbContext.Company.ToListAsync();
        }

        public async Task AddAsync(Company company)
        {
            var errores = new List<string>();

            if (await _appDbContext.Company.AnyAsync(c => c.CompanyName == company.CompanyName))
                errores.Add("Ya existe una empresa con ese nombre.");

            if (await _appDbContext.Company.AnyAsync(c => c.CompanyNIT == company.CompanyNIT))
                errores.Add("Ya existe una empresa con ese NIT.");

            if (await _appDbContext.Company.AnyAsync(c => c.CompanyBusinessName == company.CompanyBusinessName))
                errores.Add("Ya existe una empresa con esa razón social.");

            if (errores.Any())
                throw new ApplicationException(string.Join(" ", errores));

            _appDbContext.Company.Add(company);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Company>> GetByIdsAsync(IEnumerable<long> companyIds)
        {
            return await _appDbContext.Company
                .Where(c => companyIds.Contains(c.CompanyId))
                .ToListAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<Company> companies)
        {
            foreach (var company in companies)
            {
                if (company.CompanyState == 'I')
                {
                    throw new ApplicationException("La empresa ya se encuentra inactiva.");
                }

                company.CompanyState = 'I';
                _appDbContext.Company.Update(company);
            }

            await _appDbContext.SaveChangesAsync();
        }


        public async Task<Company?> GetByIdAsync(long companyId)
        {
            return await _appDbContext.Company.FindAsync((int)companyId);
        }

        public async Task UpdateAsync(Company company)
        {
            var errores = new List<string>();

            if (await _appDbContext.Company
                .AnyAsync(c => c.CompanyName == company.CompanyName && c.CompanyId != company.CompanyId))
                errores.Add("Ya existe una empresa con ese nombre.");

            if (await _appDbContext.Company
                .AnyAsync(c => c.CompanyNIT == company.CompanyNIT && c.CompanyId != company.CompanyId))
                errores.Add("Ya existe una empresa con ese NIT.");

            if (await _appDbContext.Company
                .AnyAsync(c => c.CompanyBusinessName == company.CompanyBusinessName && c.CompanyId != company.CompanyId))
                errores.Add("Ya existe una empresa con esa razón social.");

            if (errores.Any())
                throw new ApplicationException(string.Join(" ", errores));

            _appDbContext.Company.Update(company);
            await _appDbContext.SaveChangesAsync();
        }
    }
}
