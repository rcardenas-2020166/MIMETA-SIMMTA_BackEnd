namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class Bank
    {
        public int BankId { get; set; }
        public string? BankName { get; set; }
        public char BankState { get; set; }
        public DateTime? BankDateCreated { get; set; } = null;
        public DateTime? BankDateModified { get; set; } = null;

        public ICollection<AgencyBankAccount> AgencyBankAccounts { get; set; }

    }

    public class BankStateCounter
    {
        public int Actives { get; set; }
        public int Inactives { get; set; }
    }
}
