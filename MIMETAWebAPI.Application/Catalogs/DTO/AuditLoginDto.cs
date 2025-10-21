using System.Text.Json.Serialization;

namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class AuditLoginDto
    {
        [JsonPropertyName("IdAuditLogin")]
        public int IdAuditLogin { get; set; }
        
        [JsonPropertyName("Username")]
        public string Username { get; set; }
        
        [JsonPropertyName("PasswordEntered")]
        public string PasswordEntered { get; set; }
        
        [JsonPropertyName("IPLogin")]
        public string IPLogin { get; set; }
        
        [JsonPropertyName("Country")]
        public string? Country { get; set; }
        
        [JsonPropertyName("CountryCode")]
        public string? CountryCode { get; set; }
        
        [JsonPropertyName("City")]
        public string? City { get; set; }
        
        [JsonPropertyName("Latitude")]
        public string? Latitude { get; set; }
        
        [JsonPropertyName("Longitude")]
        public string? Longitude { get; set; }
        
        [JsonPropertyName("DeviceLogin")]
        public string? DeviceLogin { get; set; }
        
        [JsonPropertyName("LoginStatus")]
        public string LoginStatus { get; set; }
        
        [JsonPropertyName("LoginDate")]
        public DateTime LoginDate { get; set; }
    }
}
