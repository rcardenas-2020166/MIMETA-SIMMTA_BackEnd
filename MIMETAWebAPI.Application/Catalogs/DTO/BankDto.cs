namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class BankDto
    {
        public int BankId { get; set; }
        public string BankName { get; set; }
        public char BankState { get; set; }
        public DateTime? BankDateCreated { get; set; } = null;
        public DateTime? BankDateModified { get; set; } = null;
    }
}
