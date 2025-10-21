using System.Text.Json.Serialization;

namespace MIMETAWebAPI.Domain.Entities.CreditInversion.Customer
{
    public class CustomerResidence
    {
        public int CustomerResidenceId { get; set; }
        public int CustomerId { get; set; }
        public string? ResidenceAddress { get; set; } = string.Empty;
        public string? ResidenceType { get; set; } = string.Empty;
        public string? ResidenceDepartment { get; set; } = string.Empty;
        public string? ResidenceMunicipality { get; set; } = string.Empty;
        public string? ResidenceTime { get; set; } = string.Empty;
        public string? ResidenceTimeUnit { get; set; } = string.Empty;
        public string? ResidenceLatitude { get; set; } = string.Empty;
        public string? ResidenceLongitude { get; set; } = string.Empty;
        public DateTime? DateCreated { get; set; }
        public DateTime? DateModified { get; set; }

        [JsonIgnore]
        public Customer Customer { get; set; } = null!;
    }
}
