namespace MIMETAWebAPI.Application.CreditInversion.DTO
{
    public class SaveChangesDto
    {
        // Datos Generales //
        public string? CustomerNIT { get; set; }

        // Individual //
        public string? CustomerFullName { get; set; }
        public string? CustomerType { get; set; }
        public string? CustomerNationality { get; set; }
        public string? CustomerOtherNationality { get; set; }
        public DateTime? CustomerBirthDate { get; set; }

        // Juridico //
        public string? CustomerLegalName { get; set; }
        public string? CustomerCommercialName { get; set; }
        public DateTime? CustomerConstitutionDate { get; set; }
        public string? CustomerRegistrationNumber { get; set; }
        public string? CustomerFolio { get; set; }
        public string? CustomerBook { get; set; }
        public string? CustomerCommercialPatentNumber { get; set; }
        public string? CustomerCompanyPatentNumber { get; set; }


        // Datos Identificación //
        public string? CustomerDocumentType { get; set; }
        public string? CustomerDocumentNumber { get; set; }
        public string? CustomerDocumentDepartment { get; set; }
        public string? CustomerDocumentMunicipality { get; set; }
        public string? CustomerDocumentCountry { get; set; }
        public int? CustomerDocumentInstitution { get; set; }
        public string? CustomerCivilStateDocument { get; set; }
        public string? CustomerCivilState { get; set; }
        public string? CustomerGender { get; set; }

        // Datos Residencia //
        public string? CustomerResidenceType { get; set; }
        public string? CustomerResidenceAddress { get; set; }
        public string? CustomerResidenceDepartment { get; set; }
        public string? CustomerResidenceMunicipality { get; set; }
        public string? CustomerResidenceTime { get; set; }
        public string? CustomerResidenceTimeUnit { get; set; }
        public string? CustomerResidenceLatitude { get; set; }
        public string? CustomerResidenceLongitude { get; set; }
    }
}
