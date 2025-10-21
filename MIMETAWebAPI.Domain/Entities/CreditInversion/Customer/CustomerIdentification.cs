using System.Text.Json.Serialization;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Entities.CreditInversion.Customer
{
    public class CustomerIdentification
    {
        public int CustomerIdentificationId { get; set; }
        public int CustomerId { get; set; }
        public string? DocumentType { get; set; } = string.Empty;
        public string? DocumentNumber { get; set; } = string.Empty;
        public string? DocumentDepartment { get; set; } = string.Empty;
        public string? DocumentMunicipality { get; set; } = string.Empty;
        public string? DocumentCountry { get; set; } = string.Empty;
        public string? CivilStateDocument { get; set; } = string.Empty;
        public string? CivilState { get; set; } = string.Empty;
        public string? Gender { get; set; } = string.Empty;
        public int? InstitutionDocumentId { get; set; }

        public DateTime? DateCreated { get; set; }
        public DateTime? DateModified { get; set; }

        [JsonIgnore]
        public Customer Customer { get; set; } = null!;

        public InstitutionDocument? InstitutionDocument { get; set; } = null!;
    }
}
