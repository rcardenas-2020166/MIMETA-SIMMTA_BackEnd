using MIMETAWebAPI.Application.Utils.Interfaces;
using MIMETAWebAPI.Domain.Repository.CreditInversion;

namespace MIMETAWebAPI.Application.Utils.Service
{
    public class CustomerCodeGeneratorService : ICustomerCodeGenerator
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerCodeGeneratorService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<string> GenerateUniqueCustomerCodeAsync(int? agencyId, string customerType)
        {
            var agencyCode = agencyId?.ToString("D3") ?? "000";

            string customerTypeCode = customerType?.ToUpper() switch
            {
                "I" => "01",
                "J" => "02",
                _ => throw new ArgumentException("Tipo de cliente inválido.")
            };

            var sequentialNumber = await _customerRepository.GetNextSequentialNumberAsync(
                $"{agencyCode}", customerTypeCode
            );

            return $"{agencyCode}{sequentialNumber:D3}{customerTypeCode}";
        }
    }

}
