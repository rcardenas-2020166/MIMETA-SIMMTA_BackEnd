using MIMETAWebAPI.Application.Utils.Interfaces;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Utils.Service
{
    public class EmployeeCodeGeneratorService : IEmployeeCodeGenerator
    {
        private readonly IUserRepository _userRepository;

        public EmployeeCodeGeneratorService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<string> GenerateUniqueEmployeeCodeAsync()
        {
            string employeeCode;
            bool isUnique = false;
            int attempts = 0;
            const int maxAttempts = 100;

            do
            {
                employeeCode = GenerateEmployeeCode();
                isUnique = await _userRepository.IsEmployeeCodeUniqueAsync(employeeCode);
                attempts++;

                if (attempts >= maxAttempts)
                {
                    throw new InvalidOperationException("No se pudo generar un código de empleado único después de múltiples intentos.");
                }
            }
            while (!isUnique);

            return employeeCode;
        }

        private string GenerateEmployeeCode()
        {
            var currentYear = DateTime.Now.Year;
            var random = new Random();
            
            var yearSuffix = currentYear.ToString().Substring(2);
            var randomNumber = random.Next(1000, 9999);
            
            return $"{yearSuffix}{randomNumber:D4}";
        }
    }
}