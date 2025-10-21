using System.Text.Json.Serialization;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class InstitutionDocument
    {
        public int InstitutionDocumentId { get; set; }
        public string? InstitutionDocumentName { get; set; }

        [JsonIgnore]
        public CustomerIdentification? CustomerIdentification { get; set; }
    }
}
