namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string? CompanyBusinessName { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyAddress { get; set; }
        public string? CompanyPhone { get; set; }
        public string? CompanyEmail { get; set; }
        public string? CompanyImagePath { get; set; }
        public string? CompanyCurrency { get; set; }
        public string? CompanyNIT { get; set; }
        public char CompanyState { get; set; }
        public DateTime CompanyDateCreated { get; set; }
        public DateTime? CompanyDateModified { get; set; } = null;

        public ICollection<Agency> Agency { get; set; }

    }
}
