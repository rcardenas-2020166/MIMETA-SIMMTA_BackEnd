namespace MIMETAWebAPI.Domain.Entities.Access
{
    public class AuditLogin
    {
        public int IdAuditLogin { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordEntered { get; set; } = string.Empty;
        public string IPLogin { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? CountryCode { get; set; }
        public string? City { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? DeviceLogin { get; set; }
        public string LoginStatus { get; set; } = string.Empty;
        public DateTime LoginDate { get; set; } = DateTime.Now;
    }
}
