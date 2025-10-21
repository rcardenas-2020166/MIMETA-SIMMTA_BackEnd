using MIMETAWebAPI.Domain.Enums;

namespace MIMETAWebAPI.Application.CreditInversion.DTO
{
    public class CreateCustomerDto
    {
        public string? CustomerFullName { get; set; }
        public string? CustomerType { get; set; }
        public string? CustomerNationality { get; set; }
        public string? CustomerOtherNationality { get; set; }
        public DateTime? CustomerBirthDate { get; set; }
        public string? State { get; set; }
    }
}
