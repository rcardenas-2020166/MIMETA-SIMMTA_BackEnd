using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class AgencyRepository : IAgencyRepository
    {

        private readonly AppDbContext _appDbContext;

        public AgencyRepository(AppDbContext context) 
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<Agency>> GetAllAsync() 
        {
            return await _appDbContext.Agency
                .Include(a => a.Company)
                .Include(a => a.AgencyBankAccounts)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agency>> GetAllActivesAsync()
        {
            return await _appDbContext.Agency
                .Where(a => a.AgencyState == 'A')
                .ToListAsync();
        }

        public async Task<int> AddAsync(Agency agency, IEnumerable<AgencyBankAccount> agencyBankAccounts)
        {
            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            try
            {
                var lastAgency = await _appDbContext.Agency
                    .OrderByDescending(a => a.AgencyId)
                    .FirstOrDefaultAsync();

                var nextId = (lastAgency?.AgencyId ?? 0) + 1;
                var today = DateTime.Now.ToString("yyyyMMdd");
                agency.AgencyCode = $"{today}{nextId:D4}";
                _appDbContext.Agency.Add(agency);
                await _appDbContext.SaveChangesAsync();

                var filteredAccounts = new List<AgencyBankAccount>();

                foreach (var account in agencyBankAccounts)
                {
                    var exists = await _appDbContext.AgencyBankAccount.AnyAsync(a =>
                        a.AgencyId == agency.AgencyId &&
                        a.BankId == account.BankId &&
                        a.AccountNumber == account.AccountNumber);

                    if (!exists)
                    {
                        account.AgencyId = agency.AgencyId;
                        filteredAccounts.Add(account);
                    }
                }

                if (filteredAccounts.Any())
                {
                    _appDbContext.AgencyBankAccount.AddRange(filteredAccounts);
                    await _appDbContext.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return filteredAccounts.Count;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExistsAgency(Agency agency)
        {
            return await _appDbContext.Agency.AnyAsync(a =>
                a.AgencyName.ToLower() == agency.AgencyName.ToLower().Trim() &&
                a.CompanyId == agency.CompanyId
            );
        }
        public async Task DeleteRangeAsync(IEnumerable<Agency> agencies)
        {
            _appDbContext.Agency.RemoveRange(agencies);
            foreach (var agency in agencies)
            {
                agency.AgencyState = 'I';
                _appDbContext.Agency.Update(agency);
            }
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Agency>> GetByIdsAsync(IEnumerable<int> agenciesIds)
        {
            return await _appDbContext.Agency
                .Where(a => agenciesIds.Contains(a.AgencyId))
                .ToListAsync();
        }

    }
}
