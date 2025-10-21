namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class AgencyBankAccountDto
    {
        public int AgencyBankAccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string Currency { get; set; }
        public int AgencyId { get; set; }
        public int BankId { get; set; }
        public string? BankName { get; set; } = null;
        public char State { get; set; }
        public DateTime? DateCreated { get; set; } = null;
        public DateTime? DateModified { get; set; } = null;
    }
}
