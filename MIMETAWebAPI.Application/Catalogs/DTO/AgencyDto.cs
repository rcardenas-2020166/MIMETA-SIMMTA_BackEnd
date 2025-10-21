namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class AgencyDto
    {
        public int AgencyId { get; set; }
        public int? CompanyId { get; set; }
        public string AgencyCode { get; set; }
        public string AgencyName { get; set; }
        public string AgencyPhone { get; set; }
        public string? AgencyWhatsapp { get; set; } = null;
        public string? AgencyEmail { get; set; } = null;
        public string AgencyAddress { get; set; }
        public string? AgencyLatitude { get; set; }
        public string? AgencyLongitude { get; set; }
        public char AgencyState { get; set; }
        public DateTime? AgencyDateCreated { get; set; } = null;
        public DateTime? AgencyDateModified { get; set; } = null;
        public CompanyDto Company { get; set; }
        public List<AgencyBankAccountDto> AgencyBankAccounts { get; set; }
    }

    public class CreateAgencyDto
    {
        public int CompanyId { get; set; }
        public string AgencyName { get; set; }
        public string AgencyPhone { get; set; }
        public string AgencyWhatsapp { get; set; }
        public string? AgencyEmail { get; set; }
        public string AgencyAddress { get; set; }
        public string? AgencyLatitude { get; set; }
        public string? AgencyLongitude { get; set; }
        public char AgencyState { get; set; }
    }


    public class CreateAgencyRequest
    {
        public CreateAgencyDto Agency { get; set; }
        public List<AgencyBankAccountDto> AgencyBankAccounts { get; set; }
    }

}
