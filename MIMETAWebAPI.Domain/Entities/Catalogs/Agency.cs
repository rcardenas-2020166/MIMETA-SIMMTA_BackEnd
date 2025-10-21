namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class Agency
    {
        public int AgencyId { get; set; }
        public string? AgencyCode { get; set; }
        public string? AgencyName { get; set; }
        public string? AgencyPhone { get; set; }
        public string? AgencyWhatsapp { get; set; } = null;
        public string? AgencyEmail { get; set; } = null;
        public string? AgencyAddress { get; set; }
        public string? AgencyLatitude { get; set; }
        public string? AgencyLongitude { get; set; }
        public char AgencyState { get; set; }
        public int? CompanyId { get; set; }
        public DateTime? AgencyDateCreated { get; set; } = null;
        public DateTime? AgencyDateModified { get; set; } = null;

        // Navigation Property //
        public Company? Company { get; set; }
        public ICollection<AgencyBankAccount> AgencyBankAccounts { get; set; }
    }

    public class AgencyCreationResult
    {
        public string Message { get; set; }
        public int AccountsAdded { get; set; }
        public int AccountsSkipped { get; set; }
    }

}
