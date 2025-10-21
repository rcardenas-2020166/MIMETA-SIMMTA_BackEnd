using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Entities.CreditInversion.Customer
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; } = string.Empty;
       

        public string? CustomerType { get; set; }
        public string? NIT { get; set; }

        // Individual //
        public DateTime? BirthDate { get; set; }
        public string? FullName { get; set; }
        public string? Nationality { get; set; }
        public string? OtherNationality { get; set; }

        // Juridico //
        public string? LegalName { get; set; }
        public string? CommercialName { get; set; }
        public DateTime? ConstitutionDate { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Folio { get; set; }
        public string? Book { get; set; }
        public string? CommercialPatentNumber { get; set; }
        public string? CompanyPatentNumber { get; set; }

        public string? State { get; set; }


        public DateTime? DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int IdUserCreated { get; set; }
        public int? IdUserModified { get; set; }
        public int? AgencyId { get; set; }

        public User UserCreated { get; set; } = null!;
        public User? UserModified { get; set; }
        public Agency? Agency { get; set; }

        public CustomerIdentification? CustomerIdentification { get; set; }
        public CustomerResidence? CustomerResidence { get; set; }
    }
}
