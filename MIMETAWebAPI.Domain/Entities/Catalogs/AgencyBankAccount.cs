namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class AgencyBankAccount
    {
        public int AgencyBankAccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string Currency { get; set; }
        public int AgencyId { get; set; }
        public int BankId { get; set; }
        public char State { get; set; }
        public DateTime? DateCreated { get; set; } = null;
        public DateTime? DateModified { get; set; } = null;

        // Navigation Property //
        public Bank Bank { get; set; }
        public Agency Agency { get; set; }

    }

}
