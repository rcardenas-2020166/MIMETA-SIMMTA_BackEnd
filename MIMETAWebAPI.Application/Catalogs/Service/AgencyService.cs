using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class AgencyService : IAgencyService
    {
        private readonly IAgencyRepository _agencyRepository;

        public AgencyService(IAgencyRepository agencyRepository)
        {
            _agencyRepository = agencyRepository;
        }

        public async Task <IEnumerable<AgencyDto>> GetAllAsync() 
        {
            var agencies = await _agencyRepository.GetAllAsync();
            return agencies.Select(a => new AgencyDto {
                AgencyId = a.AgencyId,
                AgencyCode = a.AgencyCode,
                AgencyName = a.AgencyName,
                AgencyPhone = a.AgencyPhone,
                AgencyWhatsapp = a.AgencyWhatsapp,
                AgencyEmail = a.AgencyEmail,
                AgencyAddress = a.AgencyAddress,
                AgencyLatitude = a.AgencyLatitude,
                AgencyLongitude = a.AgencyLongitude,
                AgencyDateCreated = a.AgencyDateCreated,
                AgencyDateModified = a.AgencyDateModified,
                AgencyState = a.AgencyState,
                CompanyId = a.CompanyId,
                Company = new CompanyDto
                {
                    CompanyId = a.Company.CompanyId,
                    CompanyName = a.Company.CompanyName,
                    CompanyNIT = a.Company.CompanyNIT,
                    CompanyState = a.Company.CompanyState
                },
                AgencyBankAccounts = a.AgencyBankAccounts
                .Select(acc => new AgencyBankAccountDto
                {
                    AgencyBankAccountId = acc.AgencyBankAccountId,
                    AccountNumber = acc.AccountNumber,
                    AccountType = acc.AccountType,
                    Currency = acc.Currency,
                    AgencyId = acc.AgencyId,
                    BankId = acc.BankId,
                    State = acc.State
                }).ToList()
            });
        }

        public async Task<IEnumerable<Agency>> GetAllActivesAsync()
        {
            return await _agencyRepository.GetAllActivesAsync();
        }
        public async Task<AgencyCreationResult> AddAsync(CreateAgencyRequest createAgencyRequest)
        {
            var agency = createAgencyRequest.Agency;
            var agencyBankAccounts = createAgencyRequest.AgencyBankAccounts;

            var newAgency = new Agency
            {
                AgencyName = agency.AgencyName,
                AgencyPhone = agency.AgencyPhone,
                AgencyWhatsapp = agency.AgencyWhatsapp,
                AgencyEmail = agency.AgencyEmail,
                AgencyAddress = agency.AgencyAddress,
                AgencyLatitude = agency.AgencyLatitude,
                AgencyLongitude = agency.AgencyLongitude,
                AgencyState = agency.AgencyState,
                CompanyId = agency.CompanyId
            };

            var exists = await _agencyRepository.ExistsAgency(newAgency);
            if (exists)
                throw new ApplicationException("Ya existe una Agencia con ese nombre.");

            var mappedAccounts = agencyBankAccounts.Select(dto => new AgencyBankAccount
            {
                AccountNumber = dto.AccountNumber,
                AccountType = dto.AccountType,
                Currency = dto.Currency,
                BankId = dto.BankId,
                State = dto.State,
            }).ToList();

            var result = await _agencyRepository.AddAsync(newAgency, mappedAccounts);

            return new AgencyCreationResult
            {
                Message = "Agencia creada exitosamente.",
                AccountsAdded = result,
                AccountsSkipped = mappedAccounts.Count - result
            };
        }

        public async Task DeleteAsync(IEnumerable<int> agenciesIds)
        {
            var agencies = await _agencyRepository.GetByIdsAsync(agenciesIds);
            if (agencies is null || !agencies.Any())
                throw new ApplicationException("No se encontraron Agencias para Eliminar.");
            await _agencyRepository.DeleteRangeAsync(agencies);
        }
    }
}
