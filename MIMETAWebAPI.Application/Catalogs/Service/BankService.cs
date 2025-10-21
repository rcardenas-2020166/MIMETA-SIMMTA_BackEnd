using System.Data;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class BankService : IBankService
    {
        private readonly IBankRepository _bankRepository;

        public BankService(IBankRepository bankRepository) 
        {
            _bankRepository = bankRepository;
        }

        public async Task<IEnumerable<BankDto>> GetAllAsync() 
        {
            var banks = await _bankRepository.GetAllAsync();
            return banks.Select(b => new BankDto {
                BankId = b.BankId,
                BankName = b.BankName,
                BankState = b.BankState,
                BankDateCreated = b.BankDateCreated,
                BankDateModified = b.BankDateModified
            });
        }

        public async Task<BankStateCounter> GetCounterBankStateAsync() 
        {
            return await _bankRepository.GetCounterBankStateAsync();
        }

        public async Task AddAsync(BankDto bank) 
        {
            var exists = await _bankRepository.ExistsByNameAsync(bank.BankName);
            if (exists)
                throw new ApplicationException("Ya existe un Banco con ese nombre.");

            var newBank = new Bank
            {
                BankName = bank.BankName,
                BankState = bank.BankState
            };
            await _bankRepository.AddAsync(newBank);
        }

        public async Task DeleteAsync(IEnumerable<int> bankIds) 
        {
            var banks = await _bankRepository.GetByIdsAsync(bankIds);
            if(banks is null || !banks.Any())
                throw new ApplicationException("No se encontraron Bancos para Eliminar.");
            await _bankRepository.DeleteRangeAsync(banks);
        }

        public async Task UpdateAsync(int bankId, BankDto bankDto)
        {
            var bank = await _bankRepository.GetByIdAsync(bankId);
            if (bank is null)
                throw new ApplicationException("No se encontró el Banco para Actualizar.");

            var exists = await _bankRepository.ExistsByNameExcludingIdAsync(bankDto.BankName, bankId);
            if (exists)
                throw new ApplicationException("Ya existe un banco con ese nombre.");

            bank.BankName = bankDto.BankName;
            bank.BankState = bankDto.BankState;
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            bank.BankDateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            await _bankRepository.UpdateAsync(bank);
        }

    }
}
